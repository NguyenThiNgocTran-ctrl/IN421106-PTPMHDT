using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler login, RefreshCommandHandler refresh, InMemoryRefreshTokenStore store, ManualClock clock, Account account)
        CreateSut()
    {
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var account = TestAccounts.Member();

        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        accounts.Setup(a => a.FindByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), account.PasswordHash)).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(account)).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var login = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var refresh = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);

        return (login, refresh, store, clock, account);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        // TODO 6.4
        var (login, refresh, store, _, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass123"));

        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        Assert.NotEqual(initial.RefreshToken, rotated.RefreshToken);
        var storedOld = await store.FindByHashAsync(RefreshTokens.Hash(initial.RefreshToken));
        Assert.NotNull(storedOld);
        Assert.NotNull(storedOld.RevokedAt);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        // TODO 6.5
        var (login, refresh, _, _, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass123"));
        var rotated = await refresh.HandleAsync(new RefreshCommand(initial.RefreshToken));

        // Dùng lại token A đã thu hồi
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));

        // Token B cũng bị thu hồi theo cả phiên
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(rotated.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        // TODO 6.6
        var (login, refresh, _, clock, account) = CreateSut();
        var initial = await login.HandleAsync(new LoginCommand(account.Email, "StrongPass123"));

        clock.Advance(TimeSpan.FromDays(8));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            refresh.HandleAsync(new RefreshCommand(initial.RefreshToken)));
    }
}