// Users.Tests.Unit/Domain/Entities/UserActivityTests.cs
using Users.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.Entities;

public class UserActivityTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activityType = "Login";
        var description = "User logged in successfully";
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0";

        // Act
        var activity = UserActivity.Create(
            userId,
            activityType,
            description,
            ipAddress,
            userAgent
        );

        // Assert
        activity.Should().NotBeNull();
        activity.Id.Should().NotBeEmpty();
        activity.UserId.Should().Be(userId);
        activity.ActivityType.Should().Be(activityType);
        activity.Description.Should().Be(description);
        activity.IpAddress.Should().Be(ipAddress);
        activity.UserAgent.Should().Be(userAgent);
        activity.OccurredAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithNullOptionalFields_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activityType = "PageView";
        var description = "Viewed profile page";

        // Act
        var activity = UserActivity.Create(
            userId,
            activityType,
            description,
            null,
            null
        );

        // Assert
        activity.Should().NotBeNull();
        activity.IpAddress.Should().BeNull();
        activity.UserAgent.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldSetOccurredAtToUtcNow()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var beforeCreation = DateTime.UtcNow;

        // Act
        var activity = UserActivity.Create(
            userId,
            "Test",
            "Test activity",
            null,
            null
        );

        // Assert
        activity.OccurredAt.Should().BeOnOrAfter(beforeCreation);
        activity.OccurredAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_ShouldGenerateUniqueId()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var activity1 = UserActivity.Create(userId, "Login", "First login", null, null);
        var activity2 = UserActivity.Create(userId, "Login", "Second login", null, null);

        // Assert
        activity1.Id.Should().NotBe(activity2.Id);
    }

    [Theory]
    [InlineData("Login", "User logged in")]
    [InlineData("Logout", "User logged out")]
    [InlineData("ProfileUpdate", "Updated profile")]
    [InlineData("PasswordChange", "Changed password")]
    [InlineData("EmailVerification", "Verified email")]
    public void Create_WithDifferentActivityTypes_ShouldStoreCorrectly(
        string activityType,
        string description)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var activity = UserActivity.Create(
            userId,
            activityType,
            description,
            "192.168.1.1",
            "Chrome"
        );

        // Assert
        activity.ActivityType.Should().Be(activityType);
        activity.Description.Should().Be(description);
    }

    [Fact]
    public void Create_WithLongUserAgent_ShouldStoreCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var longUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
                           "(KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36";

        // Act
        var activity = UserActivity.Create(
            userId,
            "Login",
            "User logged in",
            "192.168.1.1",
            longUserAgent
        );

        // Assert
        activity.UserAgent.Should().Be(longUserAgent);
    }

    [Fact]
    public void Equals_WithSameId_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity1 = UserActivity.Create(userId, "Login", "Login 1", null, null);
        var activity2 = UserActivity.Create(userId, "Logout", "Logout 1", null, null);

        var sharedId = Guid.NewGuid();
        typeof(UserActivity).GetProperty("Id")!.SetValue(activity1, sharedId);
        typeof(UserActivity).GetProperty("Id")!.SetValue(activity2, sharedId);

        // Act & Assert
        activity1.Should().Be(activity2);
    }

    [Fact]
    public void Equals_WithDifferentId_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity1 = UserActivity.Create(userId, "Login", "Login", null, null);
        var activity2 = UserActivity.Create(userId, "Logout", "Logout", null, null);

        // Act & Assert
        activity1.Should().NotBe(activity2);
    }

    [Fact]
    public void GetHashCode_WithSameId_ShouldReturnSameHashCode()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity1 = UserActivity.Create(userId, "Login", "Login", null, null);
        var activity2 = UserActivity.Create(userId, "Logout", "Logout", null, null);

        var sharedId = Guid.NewGuid();
        typeof(UserActivity).GetProperty("Id")!.SetValue(activity1, sharedId);
        typeof(UserActivity).GetProperty("Id")!.SetValue(activity2, sharedId);

        // Act & Assert
        activity1.GetHashCode().Should().Be(activity2.GetHashCode());
    }

    [Theory]
    [InlineData("192.168.1.1")]
    [InlineData("10.0.0.1")]
    [InlineData("172.16.0.1")]
    [InlineData("2001:0db8:85a3:0000:0000:8a2e:0370:7334")]
    public void Create_WithDifferentIpAddresses_ShouldStoreCorrectly(string ipAddress)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var activity = UserActivity.Create(
            userId,
            "Login",
            "User logged in",
            ipAddress,
            "Chrome"
        );

        // Assert
        activity.IpAddress.Should().Be(ipAddress);
    }

    [Fact]
    public void Create_MultipleActivitiesForSameUser_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var activity1 = UserActivity.Create(userId, "Login", "First", null, null);
        var activity2 = UserActivity.Create(userId, "PageView", "Second", null, null);
        var activity3 = UserActivity.Create(userId, "Logout", "Third", null, null);

        // Assert
        activity1.UserId.Should().Be(userId);
        activity2.UserId.Should().Be(userId);
        activity3.UserId.Should().Be(userId);
        
        activity1.Id.Should().NotBe(activity2.Id);
        activity2.Id.Should().NotBe(activity3.Id);
        activity1.Id.Should().NotBe(activity3.Id);
    }
}