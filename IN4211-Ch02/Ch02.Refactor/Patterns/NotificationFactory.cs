using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Patterns;

public class EmailNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[EMAIL] To {recipient}: {message}");
}

public class SmsNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[SMS] To {recipient}: {message}");
}

public class SlackNotificationService : INotificationService
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[SLACK] To {recipient}: {message}");
}

/// <summary>Factory: tạo INotificationService theo NotificationChannel.</summary>
public class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel")
    };
}