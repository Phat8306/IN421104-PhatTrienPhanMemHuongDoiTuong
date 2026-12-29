using EduHub.Domain.Entities;
using FluentAssertions;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        // Arrange
        var registrationId = Guid.NewGuid();
        var checkIn = CheckIn.CreateForRegistration(registrationId);
        var utcNow = new DateTime(2026, 12, 30, 8, 0, 0, DateTimeKind.Utc);

        // Act
        checkIn.Verify(utcNow);

        // Assert
        checkIn.IsVerified.Should().BeTrue();
        checkIn.CheckedInAt.Should().Be(utcNow);
        checkIn.RegistrationId.Should().Be(registrationId);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        // Arrange
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var firstTime = new DateTime(2026, 12, 30, 8, 0, 0, DateTimeKind.Utc);
        checkIn.Verify(firstTime);

        // Act
        var act = () => checkIn.Verify(firstTime.AddMinutes(5));

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
