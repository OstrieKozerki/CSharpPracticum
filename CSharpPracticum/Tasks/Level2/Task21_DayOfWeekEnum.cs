using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

[TaskInfo(21)]
public sealed class Task21_DayOfWeekEnum : ITask
{
    public string Title => "enum дни недели";
    public string Description => "Описать дни недели через enum и определить тип дня.";
    public string[] Requirements => new[]
    {
        "enum DayOfWeek { Monday, ..., Sunday }",
        "IsWeekend(day) — true для Saturday/Sunday",
        "GetRussianName(day) — русское название",
        "Продемонстрировать на всех 7 днях"
    };

    public void Run()
    {
        foreach (DayOfWeek d in Enum.GetValues<DayOfWeek>())
            Console.WriteLine($"{d} → {GetRussianName(d)}, weekend={IsWeekend(d)}");
    }

    private static bool IsWeekend(DayOfWeek d)
        => d == DayOfWeek.Saturday || d == DayOfWeek.Sunday;

    private static string GetRussianName(DayOfWeek d) => d switch
    {
        DayOfWeek.Monday => "Понедельник",
        DayOfWeek.Tuesday => "Вторник",
        DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг",
        DayOfWeek.Friday => "Пятница",
        DayOfWeek.Saturday => "Суббота",
        DayOfWeek.Sunday => "Воскресенье",
        _ => "Неизвестно"
    };
}
