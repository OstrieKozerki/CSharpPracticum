using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(34)]
public sealed class Task34_LinqGroupWords : ITask
{
    public string Title => "LINQ: группировка слов по первой букве";
    public string Description => "Сгруппировать слова по первой букве.";
    public string[] Requirements => new[]
    {
        "Список слов (10+)",
        "GroupBy(w => w[0])",
        "Сортировка групп по букве",
        "Внутри группы — сортировка слов"
    };

    public void Run()
    {
        var words = new List<string>
        {
            "apple", "apricot", "banana", "berry", "cherry", "coconut",
            "date", "dragonfruit", "elderberry", "fig", "grape"
        };

        var groups = words.GroupBy(w => char.ToLowerInvariant(w[0])).OrderBy(g => g.Key);

        foreach (var g in groups)
        {
            var items = g.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine($"{char.ToUpperInvariant(g.Key)}: {string.Join(", ", items)}");
        }
    }
}
