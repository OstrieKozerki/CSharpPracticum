using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public class Temperature
{
    private double _celsius;
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15) throw new ArgumentOutOfRangeException(nameof(value), "Ниже абсолютного нуля");
            _celsius = value;
        }
    }
    public double Fahrenheit => Celsius * 9 / 5 + 32;
}

[TaskInfo(32)]
public sealed class Task32_TemperatureValidation : ITask
{
    public string Title => "Свойства с валидацией (Temperature)";
    public string Description => "Класс Temperature с валидацией в set.";
    public string[] Requirements => new[]
    {
        "Celsius с проверкой в set: не ниже -273.15",
        "При некорректном значении — ArgumentOutOfRangeException",
        "Вычисляемое свойство Fahrenheit (get)",
        "Продемонстрировать корректное и некорректное присваивание"
    };

    public void Run()
    {
        var t = new Temperature { Celsius = 25 };
        Console.WriteLine($"C={t.Celsius}, F={t.Fahrenheit:F1}");

        try { t.Celsius = -300; }
        catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Ожидаемая ошибка: {ex.Message}"); }
    }
}
