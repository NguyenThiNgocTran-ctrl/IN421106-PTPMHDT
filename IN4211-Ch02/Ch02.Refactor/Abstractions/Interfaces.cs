using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public enum NotificationChannel
{
    Email,
    Sms,
    Slack
}

public interface IAppLogger
{
    void Log(string message);
}

public interface INotificationService
{
    void Send(string recipient, string message);
}

public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}

public interface IClubRepository
{
    void Add(Club club);
    Club? GetById(Guid id);
    IReadOnlyList<Club> GetAll();
    void AddMember(Member member);
    IReadOnlyList<Member> GetMembersByClub(Guid clubId);
}

public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club, IReadOnlyList<Member> members);
}

public interface IReportStrategy
{
    string Generate(IReadOnlyList<Club> clubs, IClubRepository repository);
}