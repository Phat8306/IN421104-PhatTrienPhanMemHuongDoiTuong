using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Mô tả");
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);
        var startTime = new DateTime(2026, 12, 31, 9, 0, 0, DateTimeKind.Utc);
        var command = new CreateEventCommand(club.Id, "Workshop CI/CD", 50, startTime);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Workshop CI/CD");
        result.ClubId.Should().Be(club.Id);
        result.Capacity.Should().Be(50);
        mockEvents.Verify(e => e.AddAsync(It.Is<Event>(ev => ev.Name == "Workshop CI/CD"), default), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException(int invalidCapacity)
    {
        // Arrange
        var club = Club.Create("Tech Club", "Mô tả");
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(club.Id, default)).ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);
        var command = new CreateEventCommand(club.Id, "Workshop", invalidCapacity, DateTime.UtcNow.AddDays(1));

        // Act
        var act = () => handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
        mockEvents.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        // Arrange
        var missingClubId = Guid.NewGuid();
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(missingClubId, default)).ReturnsAsync((Club?)null);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);
        var command = new CreateEventCommand(missingClubId, "Workshop", 20, DateTime.UtcNow.AddDays(1));

        // Act
        var act = () => handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(act);
        mockEvents.Verify(e => e.AddAsync(It.IsAny<Event>(), default), Times.Never);
    }
}
