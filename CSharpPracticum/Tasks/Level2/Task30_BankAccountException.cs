using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(decimal required, decimal available)
        : base($"Недостаточно средств: нужно {required}, доступно {available}") { }
}

public class BankAccount
{
    public decimal Balance { get; private set; }
    public void Deposit(decimal amount) => Balance += amount;
    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InsufficientFundsException(amount, Balance);
        Balance -= amount;
    }
}

[TaskInfo(30)]
public sealed class Task30_BankAccountException : ITask
{
    public string Title => "BankAccount + свой Exception";
    public string Description => "Банковский счёт с собственным исключением.";
    public string[] Requirements => new[]
    {
        "BankAccount: Deposit, Withdraw",
        "InsufficientFundsException : Exception",
        "Withdraw бросает исключение при нехватке средств",
        "Продемонстрировать успех и ошибку"
    };

    public void Run()
    {
        var acc = new BankAccount();
        acc.Deposit(100);
        try
        {
            acc.Withdraw(50);
            Console.WriteLine($"Снято 50, баланс {acc.Balance}");
            acc.Withdraw(200);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}, баланс остался {acc.Balance}");
        }
    }
}
