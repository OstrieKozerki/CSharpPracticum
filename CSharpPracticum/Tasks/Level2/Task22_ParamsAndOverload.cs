using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

[TaskInfo(22)]
public sealed class Task22_ParamsAndOverload : ITask
{
    public string Title => "params-метод + перегрузка";
    public string Description => "Метод суммы с params и его перегрузка.";
    public string[] Requirements => new[]
    {
        "Sum(params int[] numbers)",
        "Перегрузка Sum(int[] numbers)",
        "Продемонстрировать Sum(1,2,3), Sum(new[]{1,2,3}), Sum()",
        "Пустой вызов — вернуть 0"
    };

    public void Run()
    {
        Console.WriteLine($"Sum(1,2,3) = {Sum(1, 2, 3)}");
        Console.WriteLine($"Sum(new[]{{1,2,3}}) = {Sum(new[] { 1, 2, 3 })}");
        Console.WriteLine($"Sum() = {Sum()}");
    }

    private static int Sum(params int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers) sum += n;
        return sum;
    }

    private static int SumArray(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers) sum += n;
        return sum;
    }
}
