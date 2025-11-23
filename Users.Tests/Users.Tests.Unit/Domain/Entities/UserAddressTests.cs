// Users.Tests.Unit/Domain/Entities/UserAddressTests.cs
using Users.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.Entities;

public class UserAddressTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var street = "123 Main Street";
        var city = "New York";
        var state = "NY";
        var postalCode = "10001";
        var country = "USA";
        var isDefault = true;

        // Act
        var address = UserAddress.Create(
            userId,
            street,
            city,
            state,
            postalCode,
            country,
            isDefault
        );

        // Assert
        address.Should().NotBeNull();
        address.Id.Should().NotBeEmpty();
        address.UserId.Should().Be(userId);
        address.Street.Should().Be(street);
        address.City.Should().Be(city);
        address.State.Should().Be(state);
        address.PostalCode.Should().Be(postalCode);
        address.Country.Should().Be(country);
        address.IsDefault.Should().Be(isDefault);
        address.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithNonDefault_ShouldSetIsDefaultToFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "NYC",
            "NY",
            "10001",
            "USA",
            false
        );

        // Assert
        address.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void Create_ShouldGenerateUniqueId()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);

        // Assert
        address1.Id.Should().NotBe(address2.Id);
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToUtcNow()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var beforeCreation = DateTime.UtcNow;

        // Act
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "NYC",
            "NY",
            "10001",
            "USA",
            false
        );

        // Assert
        address.CreatedAt.Should().BeOnOrAfter(beforeCreation);
        address.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetAsDefault_ShouldSetIsDefaultToTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "NYC",
            "NY",
            "10001",
            "USA",
            false
        );

        address.IsDefault.Should().BeFalse();

        // Act
        address.SetAsDefault();

        // Assert
        address.IsDefault.Should().BeTrue();
    }

    [Fact]
    public void RemoveDefault_ShouldSetIsDefaultToFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "NYC",
            "NY",
            "10001",
            "USA",
            true
        );

        address.IsDefault.Should().BeTrue();

        // Act
        address.RemoveDefault();

        // Assert
        address.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void SetAsDefault_CalledMultipleTimes_ShouldRemainTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);

        // Act
        address.SetAsDefault();
        address.SetAsDefault();
        address.SetAsDefault();

        // Assert
        address.IsDefault.Should().BeTrue();
    }

    [Fact]
    public void RemoveDefault_CalledMultipleTimes_ShouldRemainFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);

        // Act
        address.RemoveDefault();
        address.RemoveDefault();
        address.RemoveDefault();

        // Assert
        address.IsDefault.Should().BeFalse();
    }

    [Fact]
    public void Equals_WithSameId_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);

        var sharedId = Guid.NewGuid();
        typeof(UserAddress).GetProperty("Id")!.SetValue(address1, sharedId);
        typeof(UserAddress).GetProperty("Id")!.SetValue(address2, sharedId);

        // Act & Assert
        address1.Should().Be(address2);
    }

    [Fact]
    public void Equals_WithDifferentId_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);

        // Act & Assert
        address1.Should().NotBe(address2);
    }

    [Fact]
    public void GetHashCode_WithSameId_ShouldReturnSameHashCode()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);

        var sharedId = Guid.NewGuid();
        typeof(UserAddress).GetProperty("Id")!.SetValue(address1, sharedId);
        typeof(UserAddress).GetProperty("Id")!.SetValue(address2, sharedId);

        // Act & Assert
        address1.GetHashCode().Should().Be(address2.GetHashCode());
    }

    [Theory]
    [InlineData("USA")]
    [InlineData("Mexico")]
    [InlineData("Canada")]
    [InlineData("United Kingdom")]
    [InlineData("Brazil")]
    public void Create_WithDifferentCountries_ShouldStoreCorrectly(string country)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "City",
            "State",
            "12345",
            country,
            false
        );

        // Assert
        address.Country.Should().Be(country);
    }

    [Theory]
    [InlineData("10001", "USA")]
    [InlineData("90001", "USA")]
    [InlineData("M5H 2N2", "Canada")]
    [InlineData("SW1A 1AA", "United Kingdom")]
    public void Create_WithDifferentPostalCodes_ShouldStoreCorrectly(
        string postalCode,
        string country)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "City",
            "State",
            postalCode,
            country,
            false
        );

        // Assert
        address.PostalCode.Should().Be(postalCode);
        address.Country.Should().Be(country);
    }

    [Fact]
    public void Create_MultipleAddressesForSameUser_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);
        var address3 = UserAddress.Create(userId, "789 Pine", "Chicago", "IL", "60601", "USA", false);

        // Assert
        address1.UserId.Should().Be(userId);
        address2.UserId.Should().Be(userId);
        address3.UserId.Should().Be(userId);
        
        address1.Id.Should().NotBe(address2.Id);
        address2.Id.Should().NotBe(address3.Id);
        address1.Id.Should().NotBe(address3.Id);
    }

    [Fact]
    public void Create_WithLongStreetName_ShouldStoreCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var longStreet = "1234 Very Long Street Name Avenue Boulevard Extension West";

        // Act
        var address = UserAddress.Create(
            userId,
            longStreet,
            "NYC",
            "NY",
            "10001",
            "USA",
            false
        );

        // Assert
        address.Street.Should().Be(longStreet);
    }
}