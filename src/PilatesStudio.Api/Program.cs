using PilatesStudio.Api;
using PilatesStudio.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton<InMemoryStore>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

var api = app.MapGroup("/api");

api.MapGet("/lesson-types", (InMemoryStore store) => store.LessonTypes);

api.MapGet("/instructors", (int? lessonTypeId, InMemoryStore store) =>
{
    lock (store.Sync)
        return store.Instructors
            .Where(i => lessonTypeId is null || i.CanTeach(lessonTypeId.Value))
            .ToList();
});

api.MapPost("/instructors", (CreateInstructor request, InMemoryStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
        return Results.BadRequest(new { error = "Ad boş olamaz." });
    if (request.LessonTypeIds is null ||
        request.LessonTypeIds.Any(id => store.LessonTypes.All(t => t.Id != id)))
        return Results.BadRequest(new { error = "Geçersiz ders türü." });

    lock (store.Sync)
    {
        var id = store.Instructors.Count + 1;
        var instructor = new Instructor(id, request.Name.Trim(), request.LessonTypeIds);
        store.Instructors.Add(instructor);
        return Results.Created($"/api/instructors/{id}", instructor);
    }
});

api.MapGet("/lessons", (int? instructorId, InMemoryStore store) =>
{
    lock (store.Sync)
        return store.Lessons
            .Where(l => instructorId is null || l.InstructorId == instructorId)
            .OrderBy(l => l.Date).ThenBy(l => l.StartHour)
            .ToList();
});

api.MapPost("/lessons", (CreateLesson request, InMemoryStore store) =>
{
    lock (store.Sync)
    {
        var instructor = store.Instructors.FirstOrDefault(i => i.Id == request.InstructorId);
        if (instructor is null)
            return Results.NotFound(new { error = "Hoca bulunamadı." });

        var lesson = new Lesson(store.Lessons.Count + 1, request.InstructorId,
            request.LessonTypeId, request.Date, request.StartHour, request.Capacity);

        var error = ScheduleRules.Validate(lesson, instructor, store.Lessons);
        if (error is not null)
            return Results.BadRequest(new { error });

        store.Lessons.Add(lesson);
        return Results.Created($"/api/lessons/{lesson.Id}", lesson);
    }
});

app.Run();

record CreateInstructor(string Name, List<int> LessonTypeIds);
record CreateLesson(int InstructorId, int LessonTypeId,
    DateOnly Date, int StartHour, int Capacity);
