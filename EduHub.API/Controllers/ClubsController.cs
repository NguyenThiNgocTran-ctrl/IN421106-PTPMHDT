[ApiController]
[Route("api/[controller]")]
[Authorize] // TODO 3.6: phải đăng nhập mới được gọi mọi action; thiếu token -> 401
public class ClubsController(EduHubDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await db.Clubs.Select(c => new { c.Id, c.Name, c.Description }).ToListAsync(ct));

    [HttpPost]
    [Authorize(Policy = Policies.AdminOnly)] // TODO 3.7: chỉ Admin được tạo CLB
    public async Task<IActionResult> Create([FromBody] CreateClubRequest req, CancellationToken ct)
    {
        var club = Club.Create(req.Name, req.Description ?? "");
        db.Clubs.Add(club);
        await db.SaveChangesAsync(ct);
        return Created($"/api/clubs/{club.Id}", new { club.Id, club.Name });
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Policies.AdminOnly)] // TODO 3.8: chỉ Admin được xoá CLB (Member -> 403)
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var club = await db.Clubs.FindAsync([id], ct);
        if (club is null) return NotFound();
        db.Clubs.Remove(club);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}