using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public class ClubService
{
    private readonly IClubRepository _repository;
    private readonly INotificationServiceFactory _notificationFactory;
    private readonly IAppLogger _logger;

    public ClubService(
        IClubRepository repository,
        INotificationServiceFactory notificationFactory,
        IAppLogger logger)
    {
        _repository = repository;
        _notificationFactory = notificationFactory;
        _logger = logger;
    }

    public Club CreateClub(string name, string description, string presidentEmail, NotificationChannel channel = NotificationChannel.Email)
    {
        var club = Club.Create(name, description);
        _repository.Add(club);
        _logger.Log($"Club created: {club.Name}");

        var notifier = _notificationFactory.Create(channel);
        notifier.Send(presidentEmail, $"Club '{club.Name}' has been created.");
        return club;
    }

    public Member AddMemberToClub(Guid clubId, string memberName, string email)
    {
        var club = _repository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var currentCount = _repository.GetMembersByClub(clubId).Count;
        if (!club.HasRoom(currentCount))
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members)");

        var member = new Member { Id = Guid.NewGuid(), Name = memberName, Email = email, ClubId = clubId };
        _repository.AddMember(member);

        _notificationFactory.Create(NotificationChannel.Email).Send(email, $"Welcome to {club.Name}!");
        _notificationFactory.Create(NotificationChannel.Slack).Send(club.Name, $"{memberName} joined {club.Name}");
        return member;
    }

    public IReadOnlyList<Club> GetAllClubs() => _repository.GetAll();
}

public class EventService
{
    private readonly IClubRepository _repository;
    private readonly List<IEventObserver> _observers = new();

    public EventService(IClubRepository repository)
    {
        _repository = repository;
    }

    public void Subscribe(IEventObserver observer) => _observers.Add(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _repository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var ev = new Event { Id = Guid.NewGuid(), ClubId = clubId, Title = title, Date = date };
        var members = _repository.GetMembersByClub(clubId);

        foreach (var observer in _observers)
        {
            observer.OnEventCreated(ev, club, members);
        }

        return ev;
    }
}

public class ReportService
{
    private readonly IClubRepository _repository;
    private readonly IAppLogger _logger;

    public ReportService(IClubRepository repository, IAppLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public string Generate(IReportStrategy strategy)
    {
        var clubs = _repository.GetAll();
        var output = strategy.Generate(clubs, _repository);
        _logger.Log($"Report generated using {strategy.GetType().Name} for {clubs.Count} clubs.");
        return output;
    }
}