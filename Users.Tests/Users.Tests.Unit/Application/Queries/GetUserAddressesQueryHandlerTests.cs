// Users.Tests.Unit/Application/Queries/GetUserAddressesQueryHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Handlers;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Queries;

public class GetUserAddressesQueryHandlerTests
{
    private readonly Mock<IUserAddressRepository> _addressRepositoryMock;
    private readonly GetUserAddressesQueryHandler _handler;

    public GetUserAddressesQueryHandlerTests()
    {
        _addressRepositoryMock = new Mock<IUserAddressRepository>();
        _handler = new GetUserAddressesQueryHandler(_addressRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithAddresses_ShouldReturnAllUserAddresses()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main St", "NYC", "NY", "10001", "USA", true);
        var address2 = UserAddress.Create(userId, "456 Oak Ave", "LA", "CA", "90001", "USA", false);
        var address3 = UserAddress.Create(userId, "789 Pine Rd", "Chicago", "IL", "60601", "USA", false);

        var addresses = new List<UserAddress> { address1, address2, address3 };

        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(addresses);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(a => a.Street == "123 Main St");
        result.Should().Contain(a => a.Street == "456 Oak Ave");
        result.Should().Contain(a => a.Street == "789 Pine Rd");
    }

    [Fact]
    public async Task Handle_WithNoAddresses_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserAddress>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldMapAllAddressProperties()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        
        var address = UserAddress.Create(
            userId,
            "123 Main Street",
            "New York",
            "NY",
            "10001",
            "USA",
            true
        );
        typeof(UserAddress).GetProperty("Id")!.SetValue(address, addressId);

        var addresses = new List<UserAddress> { address };
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(addresses);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        
        var dto = result.First();
        dto.Id.Should().Be(addressId);
        dto.UserId.Should().Be(userId);
        dto.Street.Should().Be("123 Main Street");
        dto.City.Should().Be("New York");
        dto.State.Should().Be("NY");
        dto.PostalCode.Should().Be("10001");
        dto.Country.Should().Be("USA");
        dto.IsDefault.Should().BeTrue();
        dto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_WithDefaultAddress_ShouldIdentifyDefault()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", true);

        var addresses = new List<UserAddress> { address1, address2 };
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(addresses);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().ContainSingle(a => a.IsDefault);
        result.First(a => a.IsDefault).Street.Should().Be("456 Oak");
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserAddress>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldReturnAddressesInCorrectOrder()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        // Crear direcciones con diferentes tiempos
        var address1 = UserAddress.Create(userId, "First", "NYC", "NY", "10001", "USA", false);
        await Task.Delay(10);
        var address2 = UserAddress.Create(userId, "Second", "LA", "CA", "90001", "USA", true);
        await Task.Delay(10);
        var address3 = UserAddress.Create(userId, "Third", "Chicago", "IL", "60601", "USA", false);

        // El repositorio devuelve ordenado por IsDefault desc, luego CreatedAt desc
        var addresses = new List<UserAddress> { address2, address3, address1 };
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(addresses);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(3);
        result[0].IsDefault.Should().BeTrue(); // Default primero
        result[0].Street.Should().Be("Second");
    }

    [Theory]
    [InlineData("USA")]
    [InlineData("Mexico")]
    [InlineData("Canada")]
    public async Task Handle_WithDifferentCountries_ShouldReturnCorrectly(string country)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(userId, "123 Main", "City", "State", "12345", country, false);
        var addresses = new List<UserAddress> { address };
        var query = new GetUserAddressesQuery(userId);

        _addressRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(addresses);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result[0].Country.Should().Be(country);
    }
}