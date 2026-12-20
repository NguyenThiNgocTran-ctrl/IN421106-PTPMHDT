namespace EduHub.Ch01.Domain;

/// <summary>Thành viên sinh viên của câu lạc bộ.</summary>
public class Member
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string StudentCode { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim();
        StudentCode = studentCode.Trim();
        JoinedAt = DateTime.UtcNow;
    }

    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));

        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Mã sinh viên không được để trống.", nameof(studentCode));

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ (phải chứa '@').", nameof(email));

        return new Member(name, email, studentCode);
    }

    public bool IsActive() => !string.IsNullOrWhiteSpace(StudentCode) && JoinedAt <= DateTime.UtcNow;

    public override string ToString() => $"{Name} ({StudentCode})";
}