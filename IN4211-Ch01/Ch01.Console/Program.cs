using System.Text;
using EduHub.Ch01.Domain;

Console.OutputEncoding = Encoding.UTF8;

const string Separator = "------------------------------------------------------------";

// ═══════════════════════════════════════════════════════════════
//  EduHub Ch01 — Console demo (luồng nghiệp vụ đầy đủ)
// ═══════════════════════════════════════════════════════════════

Console.WriteLine("=== EduHub — Club & Event Management ===");

// TODO 1: Tạo CLB "Tech Club" với mô tả phù hợp
var club = Club.Create(
    "Tech Club",
    "Câu lạc bộ công nghệ dành cho sinh viên yêu thích lập trình và AI."
);

Console.WriteLine(Separator);
Console.WriteLine($"[CLB] {club.Name} | ID: {club.Id}");
Console.WriteLine($"Mô tả: {club.Description}");

// TODO 2: Tạo 3 Member, thêm vào CLB
var member1 = Member.Create("Nguyễn Văn An", "an.nv@eduhub.edu.vn", "SV001");
var member2 = Member.Create("Trần Thị Bình", "binh.tt@eduhub.edu.vn", "SV002");
var member3 = Member.Create("Lê Minh Châu", "chau.lm@eduhub.edu.vn", "SV003");

club.AddMember(member1);
club.AddMember(member2);
club.AddMember(member3);

Console.WriteLine(Separator);
Console.WriteLine($"[Thành viên CLB] Tổng số: {club.MemberCount()}");
foreach (var member in club.Members)
{
    Console.WriteLine($"- {member} | Email: {member.Email} | Active: {member.IsActive()}");
}

// TODO 3: Tạo sự kiện "Workshop AI", capacity = 50
var workshop = Event.Create(
    club.Id,
    "Workshop AI",
    DateTime.Now.AddDays(7),
    capacity: 50,
    isOnline: false
);

Console.WriteLine(Separator);
Console.WriteLine($"[Sự kiện] {workshop.Title} | Ngày: {workshop.Date:yyyy-MM-dd HH:mm} | Online: {workshop.IsOnline}");

// TODO 4: 2 Member đăng ký (kiểm tra HasCapacity) → Pending → gọi Confirm()
var registrations = new List<Registration>();
var registeredMembers = new[] { member1, member2 };

foreach (var member in registeredMembers)
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($"Sự kiện '{workshop.Title}' đã hết chỗ, không thể đăng ký cho {member}.");
        continue;
    }

    var reg = Registration.Create(member.Id, workshop.Id);
    Console.WriteLine($"- Tạo phiếu đăng ký: {member} | Trạng thái ban đầu: {reg.Status}");

    reg.Confirm();
    registrations.Add(reg);
    Console.WriteLine($"  -> Đã xác nhận! Trạng thái hiện tại: {reg.Status}");
}

// TODO 5: 1 Member check-in
var checkIns = new List<CheckIn>();
var firstRegistration = registrations[0];
var checkIn1 = CheckIn.Create(firstRegistration, CheckIn.Methods.QrCode);
checkIns.Add(checkIn1);

Console.WriteLine(Separator);
Console.WriteLine("[Check-in]");
Console.WriteLine($"- {checkIn1.Summary()}");

// TODO 6: In báo cáo tham dự: số đăng ký, số check-in, danh sách tên
Console.WriteLine(Separator);
Console.WriteLine("[Báo cáo tham dự]");
Console.WriteLine($"Sự kiện: {workshop.Title}");
Console.WriteLine($"Số đăng ký / Sức chứa: {registrations.Count} / {workshop.Capacity}");
Console.WriteLine($"Số lượt check-in thực tế: {checkIns.Count}");

Console.WriteLine("Danh sách sinh viên đã đăng ký:");
foreach (var reg in registrations)
{
    var member = club.Members.First(m => m.Id == reg.MemberId);
    var checkedIn = checkIns.Any(c => c.RegistrationId == reg.Id);
    var statusText = checkedIn ? "Đã check-in" : "Chưa check-in";
    Console.WriteLine($"- {member} | Đăng ký: {reg.Status} | Tham dự: {statusText}");
}

Console.WriteLine(Separator);
Console.WriteLine("\n✅ Demo complete!");