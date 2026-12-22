using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public class Point : IEquatable<Point>
{
    public int X { get; }
    public int Y { get; }
    public Point(int x, int y) { X = x; Y = y; }

    public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;
    public override bool Equals(object? obj) => Equals(obj as Point);
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public override string ToString() => $"({X}, {Y})";
}

[TaskInfo(28)]
public sealed class Task28_PointEquals : ITask
{
    public string Title => "Equals / GetHashCode для Point";
    public string Description => "Переопределить Equals и GetHashCode для класса Point(x, y).";
    public string[] Requirements => new[]
    {
        "Equals(object) и GetHashCode()",
        "IEquatable<Point>",
        "Две точки с одинаковыми координатами равны",
        "HashSet<Point> не увеличивает Count на дубликате"
    };

    public void Run()
    {
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        var p3 = new Point(3, 4);

        Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
        Console.WriteLine($"p1.Equals((object)p2) = {p1.Equals((object)p2)}");

        var set = new HashSet<Point> { p1, p2, p3 };
        Console.WriteLine($"HashSet count = {set.Count} (ожидается 2)");
    }
}
