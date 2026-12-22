using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Clubs;

public class UpdateClubCommandTests
{
    [Fact]
    public async Task UpdateClub_WhenExists_ChangesNameAndSaves()
    {
        var club = Club.Create("CLB Cũ", "Mô tả cũ");
        var repo = new Mock<IClubRepository>();
        repo.Setup(r => r.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var handler = new UpdateClubCommandHandler(repo.Object);
        var result = await handler.HandleAsync(new UpdateClubCommand(club.Id, "CLB Mới", "Mô tả mới"));

        result.Name.Should().Be("CLB Mới");
        result.Description.Should().Be("Mô tả mới");
        repo.Verify(r => r.UpdateAsync(club, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateClub_WhenNotFound_ThrowsKeyNotFound()
    {
        var repo = new Mock<IClubRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Club?)null);

        var handler = new UpdateClubCommandHandler(repo.Object);
        var act = () => handler.HandleAsync(new UpdateClubCommand(Guid.NewGuid(), "CLB Mới", null));

        await act.Should().ThrowAsync<KeyNotFoundException>();
        repo.Verify(r => r.UpdateAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateClub_WhenNameEmpty_ThrowsValidationException()
    {
        var repo = new Mock<IClubRepository>();
        var handler = new UpdateClubCommandHandler(repo.Object);

        var act = () => handler.HandleAsync(new UpdateClubCommand(Guid.NewGuid(), "   ", "Mô tả"));

        await act.Should().ThrowAsync<ValidationException>();
        repo.Verify(r => r.UpdateAsync(It.IsAny<Club>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}