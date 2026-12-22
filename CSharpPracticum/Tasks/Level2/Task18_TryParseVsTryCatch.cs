using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(18)]
public sealed class Task18_TryParseVsTryCatch : ITask
{
    public string Title => "TryParse vs try/catch";
    public string Description => "Сравнить два способа обработки некорректного ввода числа.";
    public string[] Requirements => new[]
    {
        "Способ 1: int.TryParse (bool + out)",
        "Способ 2: int.Parse внутри try/catch",
        "Оба — отдельными методами",
        "Продемонстрировать на корректном и некорректном вводе"
    };

    public void Run()
    {
        string[] tests = new[] { "123", "abc" };
        foreach (string s in tests)
        {
            bool ok1 = TryParseMethod(s, out int v1);
            bool ok2 = TryCatchMethod(s, out int v2);
            Console.WriteLine($"'{s}': TryParse=({ok1}, {v1}), TryCatch=({ok2}, {v2})");
        }
    }

    private static bool TryParseMethod(string input, out int value)
        => int.TryParse(input, out value);

    private static bool TryCatchMethod(string input, out int value)
    {
        try { value = int.Parse(input); return true; }
        catch (FormatException) { value = 0; return false; }
    }
}
