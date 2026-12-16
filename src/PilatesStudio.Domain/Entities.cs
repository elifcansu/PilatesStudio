namespace PilatesStudio.Domain;

public record LessonType(int Id, string Name);

public record Instructor(int Id, string Name, IReadOnlyList<int> LessonTypeIds)
{
    public bool CanTeach(int lessonTypeId) => LessonTypeIds.Contains(lessonTypeId);
}

public record Lesson(int Id, int InstructorId, int LessonTypeId,
    DateOnly Date, int StartHour, int Capacity);
