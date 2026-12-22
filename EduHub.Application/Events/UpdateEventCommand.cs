using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Events;

public record UpdateEventCommand(Guid Id, string Name, string? Location, DateTime StartTime, int Capacity);

public class UpdateEventCommandHandler(IEventRepository events)
{
    public async Task<Event> HandleAsync(UpdateEventCommand cmd, CancellationToken ct = default)
    {
        var ev = await events.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện với Id {cmd.Id}.");

       ev.Update(cmd.Name, cmd.Location ?? "", cmd.StartTime, cmd.Capacity);
        await events.UpdateAsync(ev, ct);
        return ev;
    }
}