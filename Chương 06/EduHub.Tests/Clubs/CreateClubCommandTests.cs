using System.ComponentModel.DataAnnotations;
using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_SavesAndReturnsClub()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("  Tech Club  ", "Câu lạc bộ công nghệ");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Tech Club");
        result.Description.Should().Be("Câu lạc bộ công nghệ");
        mockRepo.Verify(r => r.AddAsync(It.Is<Club>(c => c.Name == "Tech Club"), default), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateClub_WhenNameEmpty_ThrowsValidationException(string emptyName)
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand(emptyName, "Mô tả");

        // Act
        var act = () => handler.HandleAsync(command);

        // Assert
        await Assert.ThrowsAsync<ValidationException>(act);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }
}
