using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public class Student : IComparable<Student>
{
    public string Name { get; }
    public double AverageGrade { get; }
    public Student(string name, double avg) { Name = name; AverageGrade = avg; }

    public int CompareTo(Student? other)
        => other is null ? 1 : other.AverageGrade.CompareTo(AverageGrade);

    public override string ToString() => $"{Name}: {AverageGrade:F2}";
}

public class ByNameComparer : IComparer<Student>
{
    public int Compare(Student? x, Student? y)
        => string.Compare(x?.Name, y?.Name, StringComparison.Ordinal);
}

[TaskInfo(27)]
public sealed class Task27_StudentComparable : ITask
{
    public string Title => "IComparable / IComparer<T> для Student";
    public string Description => "Научить Student сортироваться.";
    public string[] Requirements => new[]
    {
        "Student: Name, AverageGrade",
        "IComparable<Student> по среднему баллу (убывание)",
        "IComparer<Student> ByNameComparer",
        "Продемонстрировать обе сортировки"
    };

    public void Run()
    {
        var list = new List<Student> { new("Анна", 4.5), new("Борис", 3.8), new("Вика", 4.9) };

        list.Sort();
        Console.WriteLine("По среднему баллу (убывание):");
        list.ForEach(Console.WriteLine);

        list.Sort(new ByNameComparer());
        Console.WriteLine("По имени:");
        list.ForEach(Console.WriteLine);
    }
}
