using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(23)]
public sealed class Task23_NullableDemo : ITask
{
    public string Title => "Nullable-типы, ??, ?.";
    public string Description => "Продемонстрировать работу с nullable.";
    public string[] Requirements => new[]
    {
        "int? FindValue(string key)",
        "Использовать ??",
        "Использовать ?.",
        "Использовать HasValue/Value с проверкой",
        "Продемонстрировать найденный и ненайденный ключ"
    };

    public void Run()
    {
        int? found = FindValue("a");
        int? notFound = FindValue("z");

        Console.WriteLine($"found={found}, ??={found ?? 0}");
        Console.WriteLine($"notFound={notFound}, ??={notFound ?? -1}");

        if (notFound.HasValue) Console.WriteLine($"Value={notFound.Value}");
        else Console.WriteLine("notFound.HasValue == false");

        Person? maybe = null;
        Console.WriteLine($"safe name: {maybe?.Name ?? "нет человека"}");
    }

    private static int? FindValue(string key) => key == "a" ? 42 : null;
    private class Person { public string Name { get; set; } = "Иван"; }
}
