using EduHub.API.Security;
using EduHub.Application.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

public record CreateMemberRequest(string Email, string DisplayName, string Password);

/// <summary>Thành viên = người dùng có vai trò Member (ASP.NET Core Identity). Chỉ Admin quản lý.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.AdminOnly)]
public class MembersController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page, [FromQuery] int pageSize,
        [FromServices] GetMembersQueryHandler handler, CancellationToken ct)
        => Ok(await handler.HandleAsync(new GetMembersQuery(page == 0 ? 1 : page, pageSize == 0 ? 20 : pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, [FromServices] GetMemberByIdQueryHandler handler, CancellationToken ct)
    {
        var m = await handler.HandleAsync(new GetMemberByIdQuery(id), ct);
        return m is null ? NotFound() : Ok(m);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMemberRequest req, [FromServices] CreateMemberCommandHandler handler, CancellationToken ct)
    {
        var m = await handler.HandleAsync(new CreateMemberCommand(req.Email, req.DisplayName, req.Password), ct);
        return CreatedAtAction(nameof(GetById), new { id = m.Id }, m);
    }
}
