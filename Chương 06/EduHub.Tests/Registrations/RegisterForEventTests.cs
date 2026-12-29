using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _regs = new();
    private readonly Event _event;

    public RegisterForEventTests()
    {
        _event = Event.Create("Workshop Docker", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity: 2);
        _events.Setup(e => e.GetByIdAsync(_event.Id, default)).ReturnsAsync(_event);
    }

    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(1);
        var handler = new RegisterForEventCommandHandler(_events.Object, _regs.Object);

        // Act
        var result = await handler.HandleAsync(new RegisterForEventCommand(_event.Id, memberId));

        // Assert
        result.Should().NotBeNull();
        result.EventId.Should().Be(_event.Id);
        result.MemberId.Should().Be(memberId);
        result.Status.Should().Be("Confirmed");
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(false);
        _regs.Setup(r => r.CountByEventAsync(_event.Id, default)).ReturnsAsync(2);
        var handler = new RegisterForEventCommandHandler(_events.Object, _regs.Object);

        // Act
        var act = () => handler.HandleAsync(new RegisterForEventCommand(_event.Id, memberId));

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        // Arrange
        var memberId = Guid.NewGuid();
        _regs.Setup(r => r.ExistsAsync(_event.Id, memberId, default)).ReturnsAsync(true);
        var handler = new RegisterForEventCommandHandler(_events.Object, _regs.Object);

        // Act
        var act = () => handler.HandleAsync(new RegisterForEventCommand(_event.Id, memberId));

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        _regs.Verify(r => r.AddAsync(It.IsAny<Registration>(), default), Times.Never);
    }
}
