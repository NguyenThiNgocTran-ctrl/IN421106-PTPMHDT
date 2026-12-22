using EduHub.Domain.Entities;
using EduHub.Domain.Exceptions;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Registrations;

/// <summary>Huỷ đăng ký: chính chủ hoặc Admin.</summary>
public record CancelRegistrationCommand(Guid RegistrationId, Guid RequesterId, bool RequesterIsAdmin);

public class CancelRegistrationCommandHandler(IRegistrationRepository registrations)
{
    public async Task<Registration> HandleAsync(CancelRegistrationCommand cmd, CancellationToken ct = default)
    {
        var reg = await registrations.GetByIdAsync(cmd.RegistrationId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy đăng ký với Id {cmd.RegistrationId}.");

        if (reg.MemberId != cmd.RequesterId && !cmd.RequesterIsAdmin)
            throw new ForbiddenException("Bạn không có quyền huỷ đăng ký của người khác.");

        reg.Cancel();
        await registrations.UpdateAsync(reg, ct);
        return reg;
    }
}

public record ConfirmRegistrationCommand(Guid RegistrationId);

public class ConfirmRegistrationCommandHandler(IRegistrationRepository registrations)
{
    public async Task<Registration> HandleAsync(ConfirmRegistrationCommand cmd, CancellationToken ct = default)
    {
        var reg = await registrations.GetByIdAsync(cmd.RegistrationId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy đăng ký với Id {cmd.RegistrationId}.");

        reg.Confirm();
        await registrations.UpdateAsync(reg, ct);
        return reg;
    }
}

public record GetRegistrationsByEventQuery(Guid EventId);

public class GetRegistrationsByEventQueryHandler(IEventRepository events, IRegistrationRepository registrations)
{
    public async Task<IReadOnlyList<Registration>> HandleAsync(GetRegistrationsByEventQuery query, CancellationToken ct = default)
    {
        _ = await events.GetByIdAsync(query.EventId, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện với Id {query.EventId}.");

        return await registrations.ListByEventAsync(query.EventId, ct);
    }
}