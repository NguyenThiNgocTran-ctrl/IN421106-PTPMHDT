using EduHub.Application.Common;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Events;

public record GetEventsQuery(Guid? ClubId, int Page = 1, int PageSize = 10);

public class GetEventsQueryHandler(IEventRepository events)
{
    public const int MaxPageSize = 100;

    public async Task<PagedResult<Event>> HandleAsync(GetEventsQuery query, CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var (items, total) = await events.GetPagedAsync(query.ClubId, page, pageSize, ct);
        return new PagedResult<Event>(items, total, page, pageSize);
    }
}

public record GetEventByIdQuery(Guid Id);

public class GetEventByIdQueryHandler(IEventRepository events)
{
    /// <summary>Trả null nếu không có sự kiện (controller đổi thành 404).</summary>
    public Task<Event?> HandleAsync(GetEventByIdQuery query, CancellationToken ct = default)
        => events.GetByIdAsync(query.Id, ct);
}