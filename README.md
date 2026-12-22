# EduHub — Bài tập lớn (starter)

**Môn:** IN4211 — Phát triển phần mềm hướng đối tượng
**Hệ thống:** Quản lý câu lạc bộ và sự kiện sinh viên. Đề bài và rubric: `../de-bai.html`, `../rubric.html`.

Starter là EduHub sau Ch06: Clean Architecture 4 lớp, JWT + Argon2id + Identity + policy, QR check-in, rate limiting, test, Dockerfile, docker-compose và GitHub Actions đều đã chạy được. Bạn hoàn thiện các đoạn `TODO` bên dưới để đủ yêu cầu bài tập lớn. `dotnet build` và `dotnet test` xanh ngay từ đầu (các test chưa viết được đánh `Skip`).

## Kiến trúc

```
EduHub.Domain          Entities, interface repository, DomainException (không phụ thuộc ai)
EduHub.Application     Handler (use case), PagedResult, interface dịch vụ
EduHub.Infrastructure  EF Core + PostgreSQL, Identity, repository, JWT, Argon2id, QR
EduHub.API             Controller, middleware, Program.cs (nối DI)
EduHub.Tests           xUnit + Moq + FluentAssertions; integration test bằng WebApplicationFactory
```

Người dùng là `AppUser` (ASP.NET Core Identity, vai trò `Admin` hoặc `Member`). Không có entity `Member` riêng: "Member" trong đề là người dùng có vai trò Member, và `Registration.MemberId` là Id của `AppUser`.

## Danh sách TODO

Tìm nhanh bằng `grep -rn "TODO" --include=*.cs .` Controller đã viết sẵn; chỗ cần làm là handler, repository, middleware và dữ liệu.

### 1. Clubs, Events (Application, Infrastructure)
- [ ] `Application/Clubs/UpdateClubCommand.cs`: cập nhật CLB (PUT /api/clubs/{id})
- [ ] `Application/Events/UpdateEventCommand.cs`: cập nhật sự kiện (PUT /api/events/{id})
- [ ] `Application/Events/GetEventsQuery.cs` và `Infrastructure/Persistence/Repositories.cs` (`EventRepository.GetPagedAsync`): lọc theo `clubId`, phân trang

### 2. Registrations
- [ ] `Application/Registrations/RegistrationCommands.cs`: huỷ (chính chủ hoặc Admin), xác nhận (Admin), danh sách theo sự kiện
- [ ] `Infrastructure/Persistence/Repositories.cs` (`RegistrationRepository.ListByEventAsync`)

### 3. Members
- [ ] `Application/Members/MemberHandlers.cs`: danh sách (phân trang), theo id, tạo mới; không lộ `PasswordHash`
- [ ] `Infrastructure/Persistence/Repositories.cs` (`AccountRepository.ListByRoleAsync`)

### 4. Lỗi dạng ProblemDetails
- [ ] `API/Middleware/GlobalExceptionHandler.cs`: 404, 400, 403, 409, 500 với `application/problem+json`. Sau đó bỏ `Skip` của `ClubsApiTests.PostClub_WithEmptyName_Returns400`

### 5. Cơ sở dữ liệu
- [ ] `Infrastructure/Persistence/DbSeeder.cs`: tăng dữ liệu mẫu lên ít nhất 3 CLB, 5 sự kiện, 10 thành viên
- [ ] Tạo migration và commit thư mục `Migrations/` (xem lệnh bên dưới). Khi đã có migration, API tự áp migration lúc khởi động
- [ ] Rà `OnModelCreating` (Fluent API): độ dài, ràng buộc, khoá ngoại, chỉ mục

### 6. Kiểm thử, Docker, CI
- [ ] Viết các test đang `Skip` trong `EduHub.Tests` (`Clubs/`, `Events/`, `Registrations/`, `Members/`, `Integration/FinalApiTests.cs`); mọi test phải PASS, coverage từ 50%
- [ ] Giữ `docker compose up` chạy được toàn hệ thống; sửa `README.md` của repo nhóm: huy hiệu CI, bảng phân công
- [ ] Nêu trong báo cáo ít nhất hai Design Pattern đã dùng và lý do (Factory Method, Repository, Strategy... đã có sẵn trong mã)

## Lệnh thường dùng

```bash
# Test + coverage (coverage.runsettings loại thư mục Migrations/ là mã sinh tự động)
dotnet test EduHub.sln --settings coverage.runsettings --collect:"XPlat Code Coverage" --results-directory ./coverage

# Chạy cả hệ thống (API + PostgreSQL)
cp .env.example .env          # DB_PASSWORD và JwtSettings__Secret (khoá JWT >= 32 ký tự)
docker compose up -d --build
curl http://localhost:8080/healthz   # Swagger: http://localhost:8080/swagger

# Chạy API không Docker (không có connection string thì dùng EF Core in-memory)
export JwtSettings__Secret="<chuỗi >= 32 ký tự>"
dotnet run --project EduHub.API

# Migration (cần: dotnet tool install --global dotnet-ef)
export ConnectionStrings__DefaultConnection="Host=localhost;Database=eduhub;Username=postgres;Password=secret"
dotnet ef migrations add InitialCreate --project EduHub.Infrastructure --startup-project EduHub.API --output-dir Migrations
```

Nếu đã chạy API trước khi có migration (schema tạo bằng `EnsureCreated`), hãy xoá volume rồi chạy lại: `docker compose down -v`.

Tài khoản mẫu: `admin@eduhub.local / Admin@123` (Admin), `member@eduhub.local / Member@123` (Member), `organizer@eduhub.local / Organizer@123` (Member có claim `qr.issue`).

## Nộp bài

Làm việc nhóm trên feature branch, commit theo Conventional Commits, mở Pull Request về `main` với mô tả what, why, how to test. Chi tiết trong `../de-bai.html`.
