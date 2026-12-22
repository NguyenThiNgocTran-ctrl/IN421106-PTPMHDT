using EduHub.API.Security;
using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RegistrationsController : ControllerBase
{
    private static object ToDto(Registration r) => new { r.Id, r.MemberId, r.EventId, r.Status, r.RegisteredAt };

    /// <summary>Huỷ đăng ký: chính chủ hoặc Admin (người khác: 403).</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id, [FromServices] CancelRegistrationCommandHandler handler, CancellationToken ct)
    {
        var requester = Guid.Parse(User.FindFirst("sub")!.Value);
        var reg = await handler.HandleAsync(new CancelRegistrationCommand(id, requester, User.IsInRole(Roles.Admin)), ct);
        return Ok(ToDto(reg));
    }

    /// <summary>Admin xác nhận đăng ký (Pending sang Confirmed).</summary>
    [HttpPost("{id:guid}/confirm")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> Confirm(
        Guid id, [FromServices] ConfirmRegistrationCommandHandler handler, CancellationToken ct)
        => Ok(ToDto(await handler.HandleAsync(new ConfirmRegistrationCommand(id), ct)));
}
