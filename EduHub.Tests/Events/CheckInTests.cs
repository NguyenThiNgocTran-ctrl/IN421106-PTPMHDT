using EduHub.Domain.Entities;
using Xunit;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var now = new DateTime(2026, 12, 21, 8, 0, 0, DateTimeKind.Utc);

        checkIn.Verify(now);

        Assert.True(checkIn.IsVerified);
        Assert.Equal(now, checkIn.CheckedInAt);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var now = new DateTime(2026, 12, 21, 8, 0, 0, DateTimeKind.Utc);

        checkIn.Verify(now);

        Assert.Throws<InvalidOperationException>(() => checkIn.Verify(now.AddMinutes(5)));
    }
}