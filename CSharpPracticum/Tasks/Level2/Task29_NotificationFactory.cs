using CSharpPracticum.Common;
using System;

namespace CSharpPracticum.Tasks.Level2;

public enum NotificationType { Email, Sms, Push }

public interface INotification { void Send(string message); }
public class EmailNotification : INotification { public void Send(string m) => Console.WriteLine($"Email: {m}"); }
public class SmsNotification : INotification { public void Send(string m) => Console.WriteLine($"SMS: {m}"); }
public class PushNotification : INotification { public void Send(string m) => Console.WriteLine($"Push: {m}"); }

public static class NotificationFactory
{
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}

[TaskInfo(29)]
public sealed class Task29_NotificationFactory : ITask
{
    public string Title => "Паттерн «Фабрика» (уведомления)";
    public string Description => "Реализовать фабрику уведомлений.";
    public string[] Requirements => new[]
    {
        "INotification.Send(string)",
        "EmailNotification, SmsNotification, PushNotification",
        "NotificationFactory.Create(NotificationType)",
        "enum NotificationType { Email, Sms, Push }"
    };

    public void Run()
    {
        foreach (NotificationType t in Enum.GetValues<NotificationType>())
            NotificationFactory.Create(t).Send($"Тестовое сообщение через {t}");
    }
}
