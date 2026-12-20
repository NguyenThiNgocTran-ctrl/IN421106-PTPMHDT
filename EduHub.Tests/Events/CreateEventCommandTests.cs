using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        var club = Club.Create("CLB AI", "Nghiên cứu AI");
        var clubRepo = new Mock<IClubRepository>();
        var eventRepo = new Mock<IEventRepository>();

        clubRepo.Setup(r => r.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(eventRepo.Object, clubRepo.Object);
        var startTime = DateTime.UtcNow.AddDays(7);
        var command = new CreateEventCommand(club.Id, "Workshop .NET", 50, startTime);

        var result = await handler.HandleAsync(command);

        Assert.Equal("Workshop .NET", result.Name);
        Assert.Equal(club.Id, result.ClubId);
        Assert.Equal(50, result.Capacity);
        eventRepo.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException()
    {
        var club = Club.Create("CLB AI", "Nghiên cứu AI");
        var clubRepo = new Mock<IClubRepository>();
        var eventRepo = new Mock<IEventRepository>();

        clubRepo.Setup(r => r.GetByIdAsync(club.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(eventRepo.Object, clubRepo.Object);
        var command = new CreateEventCommand(club.Id, "Workshop lỗi", -10, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));

        eventRepo.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        var clubId = Guid.NewGuid();
        var clubRepo = new Mock<IClubRepository>();
        var eventRepo = new Mock<IEventRepository>();

        clubRepo.Setup(r => r.GetByIdAsync(clubId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Club?)null);

        var handler = new CreateEventCommandHandler(eventRepo.Object, clubRepo.Object);
        var command = new CreateEventCommand(clubId, "Workshop", 30, DateTime.UtcNow.AddDays(7));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.HandleAsync(command));

        eventRepo.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}