using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Arrange
        var ev = Event.Create("Workshop SOLID", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity: 10);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(r => r.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(0);

        var handler = new RegisterForEventCommandHandler(
            events.Object,
            registrations.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var result = await handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal(memberId, result.MemberId);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(r => r.GetByIdAsync(eventId, default)).ReturnsAsync((Event?)null);

        var handler = new RegisterForEventCommandHandler(
            events.Object,
            registrations.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var act = () => handler.HandleAsync(new RegisterForEventCommand(memberId, eventId));

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        var ev = Event.Create("Workshop SOLID", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity: 10);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(r => r.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(true);

        var handler = new RegisterForEventCommandHandler(
            events.Object,
            registrations.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var act = () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        var ev = Event.Create("Workshop SOLID", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity: 2);
        var memberId = Guid.NewGuid();
        var events = new Mock<IEventRepository>();
        var registrations = new Mock<IRegistrationRepository>();
        var uow = new Mock<IUnitOfWork>();

        events.Setup(r => r.GetByIdAsync(ev.Id, default)).ReturnsAsync(ev);
        registrations.Setup(r => r.MemberExistsAsync(memberId, default)).ReturnsAsync(true);
        registrations.Setup(r => r.ExistsAsync(memberId, ev.Id, default)).ReturnsAsync(false);
        registrations.Setup(r => r.CountActiveByEventIdAsync(ev.Id, default)).ReturnsAsync(2);

        var handler = new RegisterForEventCommandHandler(
            events.Object,
            registrations.Object,
            uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

        // Act
        var act = () => handler.HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        // Assert
        await Assert.ThrowsAsync<BusinessRuleException>(act);
        registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Never);
    }
}
