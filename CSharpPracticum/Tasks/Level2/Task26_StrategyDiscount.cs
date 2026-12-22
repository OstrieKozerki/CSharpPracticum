using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public interface IDiscountStrategy { decimal Apply(decimal price); }
public class NoDiscount : IDiscountStrategy { public decimal Apply(decimal p) => p; }
public class VipDiscount : IDiscountStrategy { public decimal Apply(decimal p) => p * 0.9m; }
public class PromoDiscount : IDiscountStrategy { public decimal Apply(decimal p) => p * 0.8m; }

public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;
    public PriceCalculator(IDiscountStrategy strategy) => _strategy = strategy;
    public decimal Calculate(decimal price) => _strategy.Apply(price);
}

[TaskInfo(26)]
public sealed class Task26_StrategyDiscount : ITask
{
    public string Title => "Паттерн «Стратегия» (скидки)";
    public string Description => "Калькулятор скидок через паттерн «Стратегия».";
    public string[] Requirements => new[]
    {
        "IDiscountStrategy.Apply(decimal)",
        "NoDiscount, VipDiscount (10%), PromoDiscount (20%)",
        "PriceCalculator принимает стратегию в конструкторе"
    };

    public void Run()
    {
        decimal price = 1000m;
        Console.WriteLine($"NoDiscount: {new PriceCalculator(new NoDiscount()).Calculate(price)}");
        Console.WriteLine($"Vip: {new PriceCalculator(new VipDiscount()).Calculate(price)}");
        Console.WriteLine($"Promo: {new PriceCalculator(new PromoDiscount()).Calculate(price)}");
    }
}
