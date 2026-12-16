namespace PilatesStudio.Domain;

public static class ScheduleRules
{
    public const int OpeningHour = 9;
    public const int ClosingHour = 22;
    public const int MaxDailyHours = 8;

    // Kural ihlali varsa hata mesajı, yoksa null döner.
    public static string? Validate(Lesson lesson, Instructor instructor,
        IEnumerable<Lesson> existingLessons)
    {
        if (lesson.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return "Hafta sonu ders açılamaz.";
        if (lesson.StartHour < OpeningHour || lesson.StartHour >= ClosingHour)
            return "Dersler 09:00-22:00 arasında olmalı.";
        if (lesson.Capacity is not (1 or 2 or 4))
            return "Kapasite 1, 2 veya 4 olmalı.";
        if (!instructor.CanTeach(lesson.LessonTypeId))
            return "Hoca bu ders türünde yetkin değil.";

        var sameDay = existingLessons
            .Where(l => l.InstructorId == instructor.Id && l.Date == lesson.Date)
            .ToList();

        if (sameDay.Any(l => l.StartHour == lesson.StartHour))
            return "Hocanın bu saatte başka dersi var.";
        if (sameDay.Count >= MaxDailyHours)
            return "Hoca günlük 8 saat sınırına ulaştı.";

        return null;
    }
}
