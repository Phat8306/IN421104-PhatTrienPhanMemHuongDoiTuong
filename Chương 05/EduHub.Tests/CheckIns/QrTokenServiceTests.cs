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
                ["QrSettings:Secret"] = "test-qr-secret-key-at-least-32-bytes-long!"
            })
            .Build();

        return new QrTokenService(config, _clock);
    }

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        // Arrange
        var service = CreateService();
        var eventId = Guid.NewGuid();
        var qr = service.Generate(eventId);

        // Act
        var validation = service.Validate(qr.Payload, out var parsedEventId);

        // Assert
        Assert.Equal(QrValidation.Valid, validation);
        Assert.Equal(eventId, parsedEventId);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        // Arrange
        var service = CreateService();
        var eventId = Guid.NewGuid();
        var qr = service.Generate(eventId);
        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));

        // Act
        var validation = service.Validate(qr.Payload, out _);

        // Assert
        Assert.Equal(QrValidation.Expired, validation);
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        // Arrange
        var service = CreateService();
        var qr1 = service.Generate(Guid.NewGuid());
        var qr2 = service.Generate(Guid.NewGuid());
        var body1 = qr1.Payload.Split('.')[0];
        var sig2 = qr2.Payload.Split('.')[1];
        var tamperedPayload = $"{body1}.{sig2}";

        // Act
        var validation = service.Validate(tamperedPayload, out var parsedEventId);

        // Assert
        Assert.Equal(QrValidation.Invalid, validation);
        Assert.Equal(Guid.Empty, parsedEventId);
    }
}
