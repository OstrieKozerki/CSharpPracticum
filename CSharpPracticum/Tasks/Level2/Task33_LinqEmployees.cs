using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

public class Employee
{
    public string Name { get; }
    public int Age { get; }
    public decimal Salary { get; }
    public string Department { get; }
    public Employee(string name, int age, decimal salary, string dept)
    { Name = name; Age = age; Salary = salary; Department = dept; }
    public override string ToString() => $"{Name} ({Age}), {Department}, {Salary}";
}

[TaskInfo(33)]
public sealed class Task33_LinqEmployees : ITask
{
    public string Title => "LINQ: сотрудники (top-3, avg по отделу, фильтр)";
    public string Description => "LINQ-запросы по списку сотрудников.";
    public string[] Requirements => new[]
    {
        "Employee: Name, Age, Salary, Department",
        "10+ сотрудников",
        "топ-3 по зарплате",
        "средняя зарплата по отделу",
        "сотрудники старше 30"
    };

    public void Run()
    {
        var employees = new List<Employee>
        {
            new("Анна", 28, 80000, "IT"),
            new("Борис", 35, 120000, "IT"),
            new("Вика", 24, 60000, "HR"),
            new("Гена", 41, 150000, "IT"),
            new("Даша", 30, 90000, "HR"),
            new("Егор", 45, 110000, "Finance"),
            new("Женя", 22, 50000, "Finance"),
            new("Зина", 38, 130000, "Finance"),
            new("Игорь", 29, 95000, "IT"),
            new("Коля", 33, 70000, "HR")
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (var e in employees.OrderByDescending(x => x.Salary).Take(3))
            Console.WriteLine("  " + e);

        Console.WriteLine("\nСредняя зарплата по отделу:");
        foreach (var g in employees.GroupBy(e => e.Department))
            Console.WriteLine($"  {g.Key}: {g.Average(e => e.Salary):F2}");

        Console.WriteLine("\nСотрудники старше 30:");
        foreach (var e in employees.Where(x => x.Age > 30))
            Console.WriteLine("  " + e);
    }
}
