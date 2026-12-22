using System.Security.Claims;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

/// <summary>
/// Dữ liệu mẫu cho demo: 3 CLB, 5 sự kiện, 1 Admin + 10 Member.
/// Chỉ chạy khi DB trống. Có migration thì áp migration, không thì EnsureCreated.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(
        EduHubDbContext db, UserManager<AppUser> users, RoleManager<AppRole> roles)
    {
        if (db.Database.IsRelational() && db.Database.GetMigrations().Any()) await db.Database.MigrateAsync();
        else await db.Database.EnsureCreatedAsync();
        if (await db.Users.AnyAsync()) return;

        foreach (var role in new[] { Roles.Admin, Roles.Member })
            await roles.CreateAsync(new AppRole(role));

        await CreateAsync(users, "admin@eduhub.local", "Quản trị viên", "Admin@123", Roles.Admin);
        await CreateAsync(users, "member@eduhub.local", "Nguyễn Văn A", "Member@123", Roles.Member);
        var organizer = await CreateAsync(users, "organizer@eduhub.local", "Trần Thị B (ban tổ chức)", "Organizer@123", Roles.Member);
        await users.AddClaimAsync(organizer, new Claim(AppClaims.Permission, AppClaims.QrIssue));

        var extraMembers = new[]
        {
            ("member2@eduhub.local", "Lê Văn C", "Member@123"),
            ("member3@eduhub.local", "Phạm Thị D", "Member@123"),
            ("member4@eduhub.local", "Hoàng Văn E", "Member@123"),
            ("member5@eduhub.local", "Huỳnh Thị F", "Member@123"),
            ("member6@eduhub.local", "Phan Văn G", "Member@123"),
            ("member7@eduhub.local", "Vũ Thị H", "Member@123"),
            ("member8@eduhub.local", "Võ Văn I", "Member@123"),
            ("member9@eduhub.local", "Đặng Thị K", "Member@123"),
        };
        foreach (var (email, name, pass) in extraMembers)
            await CreateAsync(users, email, name, pass, Roles.Member);

        var clubs = new[]
        {
            Club.Create("CLB Lập trình", "Sinh hoạt công nghệ và thuật toán hằng tuần"),
            Club.Create("CLB Âm nhạc", "Giao lưu acoustic, hát và nhạc cụ"),
            Club.Create("CLB Bóng đá", "Rèn luyện thể thao và giao hữu sinh viên"),
        };

        var events = new[]
        {
            Event.Create("Workshop JWT & Bảo mật API", clubs[0].Id, DateTime.UtcNow.AddDays(3), 50),
            Event.Create("Hackathon Mini EduHub", clubs[0].Id, DateTime.UtcNow.AddDays(10), 80),
            Event.Create("Đêm nhạc Acoustic Mùa Thu", clubs[1].Id, DateTime.UtcNow.AddDays(7), 120),
            Event.Create("Giao lưu Guitar cơ bản", clubs[1].Id, DateTime.UtcNow.AddDays(14), 40),
            Event.Create("Giải bóng đá giao hữu khoa CNTT", clubs[2].Id, DateTime.UtcNow.AddDays(21), 100),
        };
        events[0].Location = "Hội trường A";
        events[1].Location = "Phòng Lab 201";
        events[2].Location = "Sân khấu ngoài trời";
        events[3].Location = "Phòng sinh hoạt B102";
        events[4].Location = "Sân bóng mini trường";

        db.AddRange(clubs);
        db.AddRange(events);
        await db.SaveChangesAsync();
    }

    private static async Task<AppUser> CreateAsync(
        UserManager<AppUser> users, string email, string name, string password, string role)
    {
        var user = new AppUser { UserName = email, Email = email, DisplayName = name, EmailConfirmed = true };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Seed thất bại: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(user, role);
        return user;
    }
}