using EduHub.Application.CheckIns;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class QrTokenServiceTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    private QrTokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrSettings:Secret"] = "this-is-a-very-long-test-secret-key-at-least-32-bytes"
            })
            .Build();

        return new QrTokenService(config, _clock);
    }

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        // TODO 6.7
        var service = CreateService();
        var eventId = Guid.NewGuid();
        var qr = service.Generate(eventId);

        var status = service.Validate(qr.Payload, out var actualEventId);

        Assert.Equal(QrValidation.Valid, status);
        Assert.Equal(eventId, actualEventId);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        // TODO 6.8
        var service = CreateService();
        var qr = service.Generate(Guid.NewGuid());

        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));

        var status = service.Validate(qr.Payload, out _);
        Assert.Equal(QrValidation.Expired, status);
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        // TODO 6.9
        var service = CreateService();
        var qr1 = service.Generate(Guid.NewGuid());
        var qr2 = service.Generate(Guid.NewGuid());

        var tampered = $"{qr1.Payload.Split('.')[0]}.{qr2.Payload.Split('.')[1]}";

        var status = service.Validate(tampered, out _);
        Assert.Equal(QrValidation.Invalid, status);
    }
}