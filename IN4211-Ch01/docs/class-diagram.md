# Sơ đồ lớp sơ bộ — EduHub

```mermaid
classDiagram
    class Member {
        +Guid Id
        +string StudentCode
        +string FullName
        +string Email
        +DateTime CreatedAt
        +Create(studentCode, fullName, email)$ Member
        +UpdateProfile(fullName, email) void
    }

    class Club {
        +Guid Id
        +string Name
        +string Description
        +DateTime CreatedAt
        +Create(name, description)$ Club
        +AddMember(memberId) void
        +Rename(newName) void
    }

    class Event {
        +Guid Id
        +Guid ClubId "FK"
        +string Title
        +DateTime StartAt
        +string Location
        +int Capacity
        +int RegisteredCount
        +Create(clubId, title, startAt, location, capacity)$ Event
        +CanRegister() bool
        +IncreaseRegisteredCount() void
    }

    class Registration {
        +Guid Id
        +Guid EventId "FK"
        +Guid MemberId "FK"
        +string Status
        +DateTime RegisteredAt
        +Create(eventId, memberId)$ Registration
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id
        +Guid RegistrationId "FK"
        +DateTime CheckedInAt
        +Create(registrationId)$ CheckIn
        +GetAttendanceSummary() string
    }

    Club "1" --> "*" Event : tổ chức
    Member "*" -- "*" Club : tham gia
    Event "1" --> "*" Registration : có
    Member "1" --> "*" Registration : đăng ký
    Registration "1" --> "0..1" CheckIn : ghi nhận