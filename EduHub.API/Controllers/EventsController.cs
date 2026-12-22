using EduHub.API.Security;
using EduHub.Application.CheckIns;
using EduHub.Application.Events;
using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EduHub.API.Controllers;

public record CreateEventRequest(Guid ClubId, string Name, int Capacity, DateTime StartTime, string? Location);
public record UpdateEventRequest(string Name, int Capacity, DateTime StartTime, string? Location);
public record CheckInRequest(string QrPayload);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController(CheckInService checkIns) : ControllerBase
{
    private Guid CurrentMemberId => Guid.Parse(User.FindFirst("sub")!.Value);

    private static object ToDto(Event e) => new { e.Id, e.Name, e.ClubId, e.Location, e.StartTime, e.Capacity };

    /// <summary>Danh sách sự kiện, lọc theo clubId, phân trang: ?clubId=&amp;page=1&amp;pageSize=10.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? clubId, [FromQuery] int page, [FromQuery] int pageSize,
        [FromServices] GetEventsQueryHandler handler, CancellationToken ct)
    {
        var result = await handler.HandleAsync(
            new GetEventsQuery(clubId, page == 0 ? 1 : page, pageSize == 0 ? 10 : pageSize), ct);
        return Ok(new { items = result.Items.Select(ToDto), result.Total, result.Page, result.PageSize });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, [FromServices] GetEventByIdQueryHandler handler, CancellationToken ct)
    {
        var ev = await handler.HandleAsync(new GetEventByIdQuery(id), ct);
        return ev is null ? NotFound() : Ok(ToDto(ev));
    }

    [HttpPost]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Create(
        [FromBody] CreateEventRequest req, [FromServices] CreateEventCommandHandler handler, CancellationToken ct)
    {
        var ev = await handler.HandleAsync(
            new CreateEventCommand(req.ClubId, req.Name, req.Capacity, req.StartTime, req.Location), ct);
        return CreatedAtAction(nameof(GetById), new { id = ev.Id }, ToDto(ev));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateEventRequest req, [FromServices] UpdateEventCommandHandler handler, CancellationToken ct)
    {
        var ev = await handler.HandleAsync(
            new UpdateEventCommand(id, req.Name, req.Location, req.StartTime, req.Capacity), ct);
        return Ok(ToDto(ev));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Delete(Guid id, [FromServices] IEventRepository events, CancellationToken ct) =>
        await events.DeleteAsync(id, ct) ? NoContent() : NotFound();

    /// <summary>Member (hoặc Admin) đăng ký sự kiện cho chính mình (trạng thái Pending, chờ Admin xác nhận).</summary>
    [HttpPost("{id:guid}/register")]
    public async Task<IActionResult> Register(
        Guid id, [FromServices] RegisterForEventCommandHandler handler, CancellationToken ct)
    {
        var reg = await handler.HandleAsync(new RegisterForEventCommand(id, CurrentMemberId), ct);
        return Created($"/api/registrations/{reg.Id}", new { registrationId = reg.Id, reg.Status });
    }

    /// <summary>Admin xem danh sách đăng ký của sự kiện.</summary>
    [HttpGet("{id:guid}/registrations")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Registrations(
        Guid id, [FromServices] GetRegistrationsByEventQueryHandler handler, CancellationToken ct)
    {
        var regs = await handler.HandleAsync(new GetRegistrationsByEventQuery(id), ct);
        return Ok(regs.Select(r => new { r.Id, r.MemberId, r.EventId, r.Status, r.RegisteredAt }));
    }

    /// <summary>Admin (hoặc người có claim qr.issue) tạo QR hạn 15 phút cho sự kiện.</summary>
    [HttpPost("{id:guid}/generate-qr")]
    [Authorize(Policy = Policies.CanIssueQr)]
    public async Task<IActionResult> GenerateQr(
        Guid id, [FromServices] IEventRepository events, CancellationToken ct)
    {
        if (await events.GetByIdAsync(id, ct) is null) return NotFound();
        var qr = checkIns.GenerateQr(id);
        return Ok(new { qrPayload = qr.Payload, expiresAt = qr.ExpiresAt });
    }

    /// <summary>Member quét QR để điểm danh.</summary>
    [HttpPost("{id:guid}/checkin")]
    [EnableRateLimiting("checkin")]   // chống thử QR hàng loạt
    public async Task<IActionResult> CheckIn(Guid id, [FromBody] CheckInRequest req, CancellationToken ct)
    {
        var result = await checkIns.CheckInAsync(CurrentMemberId, id, req.QrPayload, ct);
        return result.Outcome switch
        {
            CheckInOutcome.Success => Ok(new { message = "Check-in thành công", checkedInAt = result.CheckedInAt }),
            CheckInOutcome.EventNotFound => Problem("Không tìm thấy sự kiện.", statusCode: StatusCodes.Status404NotFound),
            CheckInOutcome.InvalidQr => Problem("QR không hợp lệ.", statusCode: StatusCodes.Status400BadRequest),
            CheckInOutcome.ExpiredQr => Problem("QR đã hết hạn (quá 15 phút).", statusCode: StatusCodes.Status400BadRequest),
            CheckInOutcome.NotRegistered => Problem("Bạn chưa đăng ký sự kiện này.", statusCode: StatusCodes.Status403Forbidden),
            CheckInOutcome.AlreadyCheckedIn => Problem("Bạn đã check-in rồi.", statusCode: StatusCodes.Status409Conflict),
            _ => Problem(statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
