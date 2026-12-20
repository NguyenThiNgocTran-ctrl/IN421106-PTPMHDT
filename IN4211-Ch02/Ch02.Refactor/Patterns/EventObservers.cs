using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns;

public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notificationService;

    public EmailNotifier(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public void OnEventCreated(Event ev, Club club, IReadOnlyList<Member> members)
    {
        foreach (var member in members)
        {
            _notificationService.Send(member.Email, $"New event '{ev.Title}' at {club.Name} on {ev.Date:yyyy-MM-dd}");
        }
    }
}

public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    public LogNotifier(IAppLogger logger)
    {
        _logger = logger;
    }

    public void OnEventCreated(Event ev, Club club, IReadOnlyList<Member> members)
    {
        _logger.Log($"Event created: '{ev.Title}' for club '{club.Name}' ({members.Count} members notified)");
    }
}