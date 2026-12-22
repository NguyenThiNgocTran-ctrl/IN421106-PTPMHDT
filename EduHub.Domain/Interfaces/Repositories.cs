using EduHub.Domain.Entities;

namespace EduHub.Domain.Interfaces;

public interface IClubRepository
{
    Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default);
    Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Club club, CancellationToken ct = default);
    Task UpdateAsync(Club club, CancellationToken ct = default);
    /// <summary>Trả false nếu không có CLB để xoá.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IEventRepository
{
    /// <summary>Danh sách sự kiện, lọc theo CLB (nếu có), phân trang. Trả (các dòng của trang, tổng số).</summary>
    Task<(IReadOnlyList<Event> Items, int Total)> GetPagedAsync(
        Guid? clubId, int page, int pageSize, CancellationToken ct = default);
    Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Event ev, CancellationToken ct = default);
    Task UpdateAsync(Event ev, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IRegistrationRepository
{
    Task<Registration?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Registration>> ListByEventAsync(Guid eventId, CancellationToken ct = default);
    Task<int> CountByEventAsync(Guid eventId, CancellationToken ct = default);
    /// <summary>memberId là Id của người dùng (AppUser) đã đăng nhập.</summary>
    Task<bool> ExistsAsync(Guid eventId, Guid memberId, CancellationToken ct = default);
    Task AddAsync(Registration registration, CancellationToken ct = default);
    Task UpdateAsync(Registration registration, CancellationToken ct = default);
}
