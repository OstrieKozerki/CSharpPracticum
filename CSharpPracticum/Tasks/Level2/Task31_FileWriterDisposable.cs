using CSharpPracticum.Common;
using System;
using System.IO;

namespace CSharpPracticum.Tasks.Level2;

public class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    public FileWriter(string path) => _writer = new StreamWriter(path);
    public void WriteLine(string line) => _writer.WriteLine(line);
    public void Dispose() => _writer.Dispose();
}

[TaskInfo(31)]
public sealed class Task31_FileWriterDisposable : ITask
{
    public string Title => "IDisposable + using";
    public string Description => "Реализовать IDisposable для класса с файлом.";
    public string[] Requirements => new[]
    {
        "FileWriter с полем StreamWriter",
        "Dispose() закрывает StreamWriter",
        "Использование через using",
        "Продемонстрировать using-декларацию (using var)"
    };

    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "practicum_filewriter_demo.txt");

        using (var fw = new FileWriter(path))
        {
            fw.WriteLine("Первая строка");
            fw.WriteLine("Вторая строка");
        }

        using var fw2 = new FileWriter(path);
        fw2.WriteLine("Третья строка (using-декларация)");

        Console.WriteLine($"Файл записан: {path}");
        Console.WriteLine(File.ReadAllText(path));
    }
}
