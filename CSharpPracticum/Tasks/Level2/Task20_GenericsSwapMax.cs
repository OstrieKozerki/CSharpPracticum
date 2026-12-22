using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(20)]
public sealed class Task20_GenericsSwapMax : ITask
{
    public string Title => "Обобщения: Swap<T>, Max<T> с IComparable<T>";
    public string Description => "Написать обобщённые методы Swap и Max.";
    public string[] Requirements => new[]
    {
        "Swap<T>(ref T a, ref T b) — без ограничений",
        "Max<T>(T a, T b) where T : IComparable<T>",
        "Продемонстрировать на int, string, double"
    };

    public void Run()
    {
        int a = 3, b = 7; Swap(ref a, ref b);
        Console.WriteLine($"int swap: {a}, {b}; max={Max(a, b)}");

        string s1 = "apple", s2 = "banana"; Swap(ref s1, ref s2);
        Console.WriteLine($"string swap: {s1}, {s2}; max={Max(s1, s2)}");

        double d1 = 1.5, d2 = 2.5; Swap(ref d1, ref d2);
        Console.WriteLine($"double swap: {d1}, {d2}; max={Max(d1, d2)}");
    }

    private static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
    private static T Max<T>(T a, T b) where T : IComparable<T>
        => a.CompareTo(b) >= 0 ? a : b;
}
