using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;
using Xunit;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Tech Talk", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 10);

        var eventRepo = new Mock<IEventRepository>();
        var regRepo = new Mock<IRegistrationRepository>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        regRepo.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        regRepo.Setup(r => r.CountByEventAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var handler = new RegisterForEventCommandHandler(eventRepo.Object, regRepo.Object);
        var result = await handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId));

        Assert.Equal(memberId, result.MemberId);
        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal("Confirmed", result.Status);
        regRepo.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Tech Talk", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 10);

        var eventRepo = new Mock<IEventRepository>();
        var regRepo = new Mock<IRegistrationRepository>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        regRepo.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        regRepo.Setup(r => r.CountByEventAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(10);

        var handler = new RegisterForEventCommandHandler(eventRepo.Object, regRepo.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId)));

        regRepo.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        var memberId = Guid.NewGuid();
        var ev = Event.Create("Tech Talk", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 10);

        var eventRepo = new Mock<IEventRepository>();
        var regRepo = new Mock<IRegistrationRepository>();

        eventRepo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        regRepo.Setup(r => r.ExistsAsync(ev.Id, memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var handler = new RegisterForEventCommandHandler(eventRepo.Object, regRepo.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new RegisterForEventCommand(ev.Id, memberId)));

        regRepo.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}