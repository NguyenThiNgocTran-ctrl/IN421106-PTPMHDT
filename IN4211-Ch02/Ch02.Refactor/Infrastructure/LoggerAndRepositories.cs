using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure;

public class FileAppLogger : IAppLogger
{
    private readonly string _logFilePath;

    public FileAppLogger(string logFilePath = "club-log.txt")
    {
        _logFilePath = logFilePath;
    }

    public void Log(string message)
    {
        File.AppendAllText(_logFilePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
    }
}

public class ConsoleAppLogger : IAppLogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();
    private readonly List<Member> _members = new();

    public void Add(Club club) => _clubs.Add(club);
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();
    public void AddMember(Member member) => _members.Add(member);
    public IReadOnlyList<Member> GetMembersByClub(Guid clubId) =>
        _members.Where(m => m.ClubId == clubId).ToList().AsReadOnly();
}

/// <summary>Decorator: bọc IClubRepository để ghi log mỗi lần truy cập.</summary>
public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public void Add(Club club)
    {
        _logger.Log($"Adding club: {club.Name}");
        _inner.Add(club);
    }

    public Club? GetById(Guid id)
    {
        _logger.Log($"Getting club by id: {id}");
        return _inner.GetById(id);
    }

    public IReadOnlyList<Club> GetAll()
    {
        _logger.Log("Fetching all clubs");
        return _inner.GetAll();
    }

    public void AddMember(Member member)
    {
        _logger.Log($"Adding member: {member.Name} to club {member.ClubId}");
        _inner.AddMember(member);
    }

    public IReadOnlyList<Member> GetMembersByClub(Guid clubId)
    {
        _logger.Log($"Fetching members for club {clubId}");
        return _inner.GetMembersByClub(clubId);
    }
}