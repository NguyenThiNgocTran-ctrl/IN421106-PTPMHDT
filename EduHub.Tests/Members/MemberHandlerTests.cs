using System.ComponentModel.DataAnnotations;
using EduHub.Application.Abstractions;
using EduHub.Application.Members;
using EduHub.Domain.Entities;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Members;

public class MemberHandlerTests
{
    [Fact]
    public async Task GetMembers_ReturnsDtosWithoutPasswordHashAndPaged()
    {
        var accounts = new List<Account>
        {
            new(Guid.NewGuid(), "c@eduhub.local", "Cường", "HASH_SECRET_1", [Roles.Member], []),
            new(Guid.NewGuid(), "a@eduhub.local", "An", "HASH_SECRET_2", [Roles.Member], []),
            new(Guid.NewGuid(), "b@eduhub.local", "Bình", "HASH_SECRET_3", [Roles.Member], []),
        };

        var repo = new Mock<IAccountRepository>();
        repo.Setup(r => r.ListByRoleAsync(Roles.Member, It.IsAny<CancellationToken>()))
            .ReturnsAsync(accounts);

        var handler = new GetMembersQueryHandler(repo.Object);
        var result = await handler.HandleAsync(new GetMembersQuery(Page: 1, PageSize: 2));

       result.Total.Should().Be(3);
        result.Items.Should().HaveCount(2);
        result.Items[0].DisplayName.Should().Be("An");
        result.Items[1].DisplayName.Should().Be("Bình");
        typeof(MemberDto).GetProperty("PasswordHash").Should().BeNull();
    }

    [Fact]
    public async Task CreateMember_WhenIdentityRejects_ThrowsValidationException()
    {
        var repo = new Mock<IAccountRepository>();
        repo.Setup(r => r.CreateMemberAsync("dup@eduhub.local", "Trùng", "123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RegisterResult(null, ["Email đã tồn tại", "Mật khẩu quá yếu"]));

        var handler = new CreateMemberCommandHandler(repo.Object);
        var act = () => handler.HandleAsync(new CreateMemberCommand("dup@eduhub.local", "Trùng", "123"));

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Email đã tồn tại*");
    }
}