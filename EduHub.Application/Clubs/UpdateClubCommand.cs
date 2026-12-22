using System.ComponentModel.DataAnnotations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

public record UpdateClubCommand(Guid Id, string Name, string? Description);

public class UpdateClubCommandHandler(IClubRepository repo)
{
    public async Task<Club> HandleAsync(UpdateClubCommand cmd, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(cmd.Name))
            throw new ValidationException("Tên câu lạc bộ không được để trống.");

        var club = await repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy câu lạc bộ với Id {cmd.Id}.");

        club.Update(cmd.Name, cmd.Description ?? "");
        await repo.UpdateAsync(club, ct);
        return club;
    }
}