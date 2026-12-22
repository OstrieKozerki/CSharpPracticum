using CSharpPracticum.Common;
using System;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

public abstract class Animal
{
    public string Name { get; }
    protected Animal(string name) => Name = name;
    public abstract string MakeSound();
    public override string ToString() => $"{GetType().Name} по имени {Name}";
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override string MakeSound() => "Гав!";
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override string MakeSound() => "Мяу!";
}

public class Bird : Animal
{
    public Bird(string name) : base(name) { }
    public override string MakeSound() => "Чирик!";
    public void Fly() => Console.WriteLine($"{Name} летит!");
}

[TaskInfo(24)]
public sealed class Task24_AnimalHierarchy : ITask
{
    public string Title => "ООП: Animal → Dog/Cat/Bird";
    public string Description => "Построить иерархию животных.";
    public string[] Requirements => new[]
    {
        "Абстрактный Animal: Name, MakeSound(), ToString()",
        "Dog, Cat, Bird — наследники",
        "Bird.Fly()",
        "Полиморфизм через List<Animal>"
    };

    public void Run()
    {
        var animals = new List<Animal> { new Dog("Рекс"), new Cat("Мурка"), new Bird("Кеша") };
        foreach (var a in animals)
        {
            Console.WriteLine($"{a}: {a.MakeSound()}");
            if (a is Bird bird) bird.Fly();
        }
    }
}
