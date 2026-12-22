using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public interface IShape
{
    double Area();
    double Perimeter();
}

public class Circle : IShape
{
    public double Radius { get; }
    public Circle(double r) => Radius = r;
    public double Area() => Math.PI * Radius * Radius;
    public double Perimeter() => 2 * Math.PI * Radius;
}

public class Rectangle : IShape
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(double w, double h) { Width = w; Height = h; }
    public double Area() => Width * Height;
    public double Perimeter() => 2 * (Width + Height);
}

public class Triangle : IShape
{
    public double A { get; }
    public double B { get; }
    public double C { get; }
    public Triangle(double a, double b, double c) { A = a; B = b; C = c; }
    public double Perimeter() => A + B + C;
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }
}

[TaskInfo(25)]
public sealed class Task25_IShapeSort : ITask
{
    public string Title => "Интерфейс IShape + сортировка фигур";
    public string Description => "Реализовать интерфейс фигур и отсортировать их по площади.";
    public string[] Requirements => new[]
    {
        "IShape: Area(), Perimeter()",
        "Circle, Rectangle, Triangle",
        "List<IShape> из 5+ фигур",
        "Сортировка по площади"
    };

    public void Run()
    {
        var shapes = new List<IShape>
        {
            new Circle(2), new Rectangle(3, 4), new Triangle(3, 4, 5),
            new Circle(1), new Rectangle(5, 2)
        };

        Console.WriteLine("До сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s.GetType().Name}: {s.Area():F2}");

        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));

        Console.WriteLine("После сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s.GetType().Name}: {s.Area():F2}");
    }
}
