using CSharpPracticum.Common;
using System;
using System.Diagnostics;
using System.Text;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(17)]
public sealed class Task17_StringBuilderVsConcat : ITask
{
    public string Title => "StringBuilder vs конкатенация (замер)";
    public string Description => "Сравнить производительность + и StringBuilder.";
    public string[] Requirements => new[]
    {
        "Собрать строку из 10 000 чисел двумя способами",
        "Замерить Stopwatch",
        "Вывести времена и разницу",
        "Объяснить в комментарии, почему StringBuilder быстрее"
    };

    public void Run()
    {
        const int n = 10_000;

        var sw = Stopwatch.StartNew();
        string concat = "";
        for (int i = 0; i < n; i++) concat += i;
        sw.Stop();
        long concatMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < n; i++) sb.Append(i);
        string built = sb.ToString();
        sw.Stop();
        long sbMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Конкатенация: {concatMs} ms");
        Console.WriteLine($"StringBuilder: {sbMs} ms");
        Console.WriteLine($"Разница: {concatMs - sbMs} ms");
        Console.WriteLine($"Содержимое равно: {concat == built}");
        // string неизменяем: "+" каждый раз создаёт новый объект (O(n^2)).
        // StringBuilder меняет буфер in-place (амортизированно O(n)).
    }
}
