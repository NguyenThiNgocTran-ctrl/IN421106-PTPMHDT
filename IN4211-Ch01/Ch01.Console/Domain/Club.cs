namespace EduHub.Ch01.Domain;

/// <summary>Câu lạc bộ sinh viên.</summary>
public class Club
{
    private readonly List<Member> _members = new();

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    private Club(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
    }

    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(name));

        return new Club(name, description);
    }

    public void AddMember(Member member)
    {
        if (member is null)
            throw new ArgumentNullException(nameof(member), "Thành viên không được null.");

        bool isDuplicate = _members.Any(m => m.Id == member.Id || m.StudentCode == member.StudentCode);
        if (isDuplicate)
            throw new InvalidOperationException($"Thành viên '{member.StudentCode}' đã tồn tại trong câu lạc bộ.");

        _members.Add(member);
    }

    public int MemberCount() => _members.Count;
}