using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly RegisterForEventCommandHandler _handler;

    public RegisterForEventTests()
    {
        _handler = new RegisterForEventCommandHandler(
            _events.Object,
            _registrations.Object,
            _uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);
    }

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Arrange
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 10);
        var memberId = Guid.NewGuid();

        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        _registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(0);
        _uow.Setup(u => u.SaveChangesAsync(default)).ReturnsAsync(1);

        // Act
        var result = await _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        Assert.NotNull(result);
        _registrations.Verify(r => r.Add(It.Is<Registration>(
            reg => reg.MemberId == memberId && reg.EventId == ev.Id)), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        _events.Setup(e => e.GetByIdAsync(eventId, default)).ReturnsAsync((Event?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(new RegisterForEventCommand(memberId, eventId)));
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 10);
        var memberId = Guid.NewGuid();

        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 2);
        var memberId = Guid.NewGuid();

        _events.Setup(e => e.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        _registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        _registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        _registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(2);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));
        _registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}