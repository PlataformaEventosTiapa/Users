// Users.Tests.Unit/Domain/Entities/UserTests.cs
using Users.Domain.Entities;
using Users.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var keycloakId = "keycloak-123";
        var username = "john_doe";
        var email = "john@example.com";
        var firstName = "John";
        var lastName = "Doe";

        // Act
        var user = User.Create(keycloakId, username, email, firstName, lastName);

        // Assert
        user.Should().NotBeNull();
        user.Id.Should().NotBeEmpty();
        user.KeycloakId.Should().Be(keycloakId);
        user.Username.Value.Should().Be(username);
        user.Email.Value.Should().Be(email);
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.Status.Should().Be(UserStatus.Active);
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        user.UpdatedAt.Should().BeNull();
        user.LastLoginAt.Should().BeNull();
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateFieldsAndTimestamp()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var beforeUpdate = DateTime.UtcNow;

        // Act
        user.UpdateProfile("Jonathan", "Doe Jr", "+1234567890", "Software Engineer");

        // Assert
        user.FirstName.Should().Be("Jonathan");
        user.LastName.Should().Be("Doe Jr");
        user.PhoneNumber.Should().NotBeNull();
        user.PhoneNumber!.Value.Should().Be("+1234567890");
        user.Bio.Should().Be("Software Engineer");
        user.UpdatedAt.Should().NotBeNull();
        user.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }

    [Fact]
    public void UpdateProfile_WithNullPhoneNumber_ShouldNotSetPhoneNumber()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");

        // Act
        user.UpdateProfile("Jonathan", "Doe Jr", null, "Software Engineer");

        // Assert
        user.PhoneNumber.Should().BeNull();
    }

    [Fact]
    public void UpdateProfileImage_ShouldUpdateImageUrlAndTimestamp()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var imageUrl = "https://storage.example.com/profiles/john.jpg";

        // Act
        user.UpdateProfileImage(imageUrl);

        // Assert
        user.ProfileImageUrl.Should().Be(imageUrl);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void RecordLogin_ShouldUpdateLastLoginAt()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var beforeLogin = DateTime.UtcNow;

        // Act
        user.RecordLogin();

        // Assert
        user.LastLoginAt.Should().NotBeNull();
        user.LastLoginAt.Should().BeOnOrAfter(beforeLogin);
    }

    [Fact]
    public void RecordLogin_CalledMultipleTimes_ShouldUpdateToLatest()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        
        // Act
        user.RecordLogin();
        var firstLogin = user.LastLoginAt;
        
        Thread.Sleep(100);
        
        user.RecordLogin();
        var secondLogin = user.LastLoginAt;

        // Assert
        secondLogin.Should().BeAfter(firstLogin!.Value);
    }

    [Fact]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        user.Status.Should().Be(UserStatus.Active);

        // Act
        user.Deactivate();

        // Assert
        user.Status.Should().Be(UserStatus.Inactive);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_AfterDeactivate_ShouldSetStatusToActive()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        user.Deactivate();

        // Act
        user.Activate();

        // Assert
        user.Status.Should().Be(UserStatus.Active);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Suspend_ShouldSetStatusToSuspended()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");

        // Act
        user.Suspend();

        // Assert
        user.Status.Should().Be(UserStatus.Suspended);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Delete_ShouldSetStatusToDeleted()
    {
        // Arrange
        var user = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");

        // Act
        user.Delete();

        // Assert
        user.Status.Should().Be(UserStatus.Deleted);
        user.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Equals_WithSameId_ShouldReturnTrue()
    {
        // Arrange
        var user1 = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var user2 = User.Create("keycloak-456", "jane_smith", "jane@example.com", "Jane", "Smith");

        var sharedId = Guid.NewGuid();
        typeof(User).GetProperty("Id")!.SetValue(user1, sharedId);
        typeof(User).GetProperty("Id")!.SetValue(user2, sharedId);

        // Act & Assert
        user1.Should().Be(user2);
    }

    [Fact]
    public void Equals_WithDifferentId_ShouldReturnFalse()
    {
        // Arrange
        var user1 = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var user2 = User.Create("keycloak-456", "jane_smith", "jane@example.com", "Jane", "Smith");

        // Act & Assert
        user1.Should().NotBe(user2);
    }

    [Fact]
    public void GetHashCode_WithSameId_ShouldReturnSameHashCode()
    {
        // Arrange
        var user1 = User.Create("keycloak-123", "john_doe", "john@example.com", "John", "Doe");
        var user2 = User.Create("keycloak-456", "jane_smith", "jane@example.com", "Jane", "Smith");

        var sharedId = Guid.NewGuid();
        typeof(User).GetProperty("Id")!.SetValue(user1, sharedId);
        typeof(User).GetProperty("Id")!.SetValue(user2, sharedId);

        // Act & Assert
        user1.GetHashCode().Should().Be(user2.GetHashCode());
    }
}