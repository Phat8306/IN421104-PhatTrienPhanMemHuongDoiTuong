using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

// Mẫu AAA: Arrange (chuẩn bị) - Act (thực hiện) - Assert (kiểm tra).
// Mỗi test chỉ kiểm tra MỘT hành vi. Đặt tên: TênMethod_TìnhHuống_KếtQuảMongĐợi.
public class DomainTests
{
    // Test mẫu đã viết sẵn cho luật tên của Club.
    [Fact]
    public void CreateClub_WithEmptyName_ThrowsArgumentException()
    {
        // Arrange

        // Act
        var act = () => Club.Create("", "mô tả");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        // Arrange
        const string name = "Tech Club";
        const string description = "Technology club";

        // Act
        var club = Club.Create(name, description);

        // Assert
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal(name, club.Name);
        Assert.Equal(description, club.Description);
    }

    [Fact]
    public void Club_Create_WithNameLongerThanLimit_ThrowsArgumentException()
    {
        // Arrange
        var name = new string('a', Club.MaxNameLength + 1);
        const string description = "Technology club";

        // Act
        var act = () => Club.Create(name, description);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void Club_HasRoom_AtCapacityBoundary_ReturnsExpectedResult(int memberCount, bool expected)
    {
        // Arrange
        var club = Club.Create("Tech Club", "Technology club");

        // Act
        var hasRoom = club.HasRoom(memberCount);

        // Assert
        Assert.Equal(expected, hasRoom);
    }

    [Fact(Skip = "TODO: viết test Event.Register thành viên mới")]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        // Arrange

        // Act

        // Assert
    }

    [Fact(Skip = "TODO: viết test Event.Register cùng một thành viên hai lần")]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        // Arrange

        // Act

        // Assert
    }

    [Fact(Skip = "TODO: viết test Event.CheckIn khi chưa đăng ký")]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange

        // Act

        // Assert
    }
}
