using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Exceptions;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Registrations;

public class CancelConfirmRegistrationTests
{
    [Fact]
    public async Task Cancel_ByOwner_SetsCancelledAndSaves()
    {
        var ownerId = Guid.NewGuid();
        var reg = Registration.Create(ownerId, Guid.NewGuid());
        var repo = new Mock<IRegistrationRepository>();
        repo.Setup(r => r.GetByIdAsync(reg.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reg);

        var handler = new CancelRegistrationCommandHandler(repo.Object);
        var result = await handler.HandleAsync(new CancelRegistrationCommand(reg.Id, ownerId, RequesterIsAdmin: false));

        result.Status.Should().Be("Cancelled");
        repo.Verify(r => r.UpdateAsync(reg, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Cancel_ByAnotherMember_ThrowsForbidden()
    {
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
       var reg = Registration.Create(ownerId, Guid.NewGuid());

        var repo = new Mock<IRegistrationRepository>();
        repo.Setup(r => r.GetByIdAsync(reg.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reg);

        var handler = new CancelRegistrationCommandHandler(repo.Object);
        var act = () => handler.HandleAsync(new CancelRegistrationCommand(reg.Id, otherUserId, RequesterIsAdmin: false));

        await act.Should().ThrowAsync<ForbiddenException>();
        repo.Verify(r => r.UpdateAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Confirm_WhenAlreadyCancelled_ThrowsDomainException()
    {
        var reg = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        reg.Cancel();

        var repo = new Mock<IRegistrationRepository>();
        repo.Setup(r => r.GetByIdAsync(reg.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reg);

        var handler = new ConfirmRegistrationCommandHandler(repo.Object);
        var act = () => handler.HandleAsync(new ConfirmRegistrationCommand(reg.Id));

        await act.Should().ThrowAsync<DomainException>();
        repo.Verify(r => r.UpdateAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}