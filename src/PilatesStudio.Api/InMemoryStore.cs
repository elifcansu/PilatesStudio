using PilatesStudio.Domain;

namespace PilatesStudio.Api;

// Geçici veri deposu: 2. aşamada yerini EF Core alacak.
public class InMemoryStore
{
    public List<LessonType> LessonTypes { get; } =
    [
        new(1, "Reformer"), new(2, "Mat"), new(3, "Yoga")
    ];

    public List<Instructor> Instructors { get; } =
    [
        new(1, "Ayşe", [1, 2]), new(2, "Mehmet", [2, 3])
    ];

    public List<Lesson> Lessons { get; } = [];

    public Lock Sync { get; } = new();
}
