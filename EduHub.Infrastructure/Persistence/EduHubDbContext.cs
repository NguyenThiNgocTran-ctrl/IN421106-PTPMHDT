using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Member
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);

            b.Property(m => m.StudentId)
                .HasMaxLength(20)
                .IsRequired();
            b.HasIndex(m => m.StudentId)
                .IsUnique();

            b.Property(m => m.FullName)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(m => m.Email)
                .HasMaxLength(200)
                .IsRequired();
            b.HasIndex(m => m.Email)
                .IsUnique();
        });

        // Club
        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);

            b.Property(c => c.Name)
                .HasMaxLength(150)
                .IsRequired();

            b.Property(c => c.Description)
                .HasMaxLength(1000);
        });

        // Event
        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);

            b.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();

            b.Property(e => e.Capacity)
                .HasDefaultValue(100);

            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Registration
        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);

            b.Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();

            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(r => new { r.MemberId, r.EventId })
                .IsUnique();
        });
    }

    // TODO [Nhiệm vụ 1] Seed: 3 câu lạc bộ, 2 sự kiện (một sự kiện sức chứa 2 để demo "đầy"), 3 thành viên.
    // Chỉ seed khi bảng Clubs còn trống (chạy lại nhiều lần không bị nhân đôi).
    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
        {
            return;
        }

        // 3 câu lạc bộ
        var techClub = Club.Create("Tech Club", "Câu lạc bộ công nghệ và lập trình");
        var musicClub = Club.Create("Music Club", "Câu lạc bộ âm nhạc và biểu diễn");
        var englishClub = Club.Create("English Club", "Câu lạc bộ giao tiếp tiếng Anh");
        Clubs.AddRange(techClub, musicClub, englishClub);

        // 2 sự kiện (một sự kiện sức chứa 2 để demo "đầy")
        var workshop = Event.Create(
            name: "Workshop ASP.NET Core",
            clubId: techClub.Id,
            startTime: DateTime.UtcNow.AddDays(7),
            capacity: 2,
            description: "Thực hành xây dựng REST API với EF Core và PostgreSQL",
            location: "Phòng B201");

        var acousticNight = Event.Create(
            name: "Acoustic Night",
            clubId: musicClub.Id,
            startTime: DateTime.UtcNow.AddDays(14),
            capacity: 50,
            description: "Đêm nhạc giao lưu thành viên",
            location: "Hội trường A");
        Events.AddRange(workshop, acousticNight);

        // 3 thành viên
        var member1 = Member.Create("SV001", "Nguyễn Văn An", "an.nv@eduhub.edu.vn");
        var member2 = Member.Create("SV002", "Trần Thị Bình", "binh.tt@eduhub.edu.vn");
        var member3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.lh@eduhub.edu.vn");
        Members.AddRange(member1, member2, member3);

        await SaveChangesAsync(ct);
    }
}
