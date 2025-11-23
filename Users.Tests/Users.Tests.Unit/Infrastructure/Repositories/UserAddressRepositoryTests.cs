// Users.Tests.Unit/Infrastructure/Repositories/UserAddressRepositoryTests.cs
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Infrastructure.Persistence.PostgreSQL;
using Users.Infrastructure.Persistence.PostgreSQL.Repositories;
using Xunit;

namespace Users.Tests.Unit.Infrastructure.Repositories;

public class UserAddressRepositoryTests
{
    private readonly UsersDbContext _context;
    private readonly UserAddressRepository _repository;

    public UserAddressRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UsersDbContext(options);
        _repository = new UserAddressRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddAddressToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            true
        );

        // Act
        var result = await _repository.AddAsync(address);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);

        var saved = await _context.UserAddresses.FindAsync(address.Id);
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnAllAddressesForUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", false);
        var address3 = UserAddress.Create(Guid.NewGuid(), "789 Pine", "Miami", "FL", "33101", "USA", true);

        await _repository.AddAsync(address1);
        await _repository.AddAsync(address2);
        await _repository.AddAsync(address3);

        // Act
        var result = await _repository.GetByUserIdAsync(userId);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(a => a.UserId.Should().Be(userId));
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldOrderDefaultAddressFirst()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", true);
        var address3 = UserAddress.Create(userId, "789 Pine", "Miami", "FL", "33101", "USA", false);

        await _repository.AddAsync(address1);
        await _repository.AddAsync(address2);
        await _repository.AddAsync(address3);

        // Act
        var result = await _repository.GetByUserIdAsync(userId);

        // Assert
        result.Should().HaveCount(3);
        result[0].IsDefault.Should().BeTrue();
        result[0].Street.Should().Be("456 Oak");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingAddress_ShouldReturnAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);
        await _repository.AddAsync(address);

        // Act
        var result = await _repository.GetByIdAsync(address.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(address.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingAddress_ShouldReturnNull()
    {
        // Arrange
        var addressId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByIdAsync(addressId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveAsync_ShouldDeleteAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var address = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);
        await _repository.AddAsync(address);

        // Act
        await _repository.RemoveAsync(address);

        // Assert
        var deleted = await _context.UserAddresses.FindAsync(address.Id);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task GetDefaultByUserIdAsync_ShouldReturnDefaultAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", true);

        await _repository.AddAsync(address1);
        await _repository.AddAsync(address2);

        // Act
        var result = await _repository.GetDefaultByUserIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.IsDefault.Should().BeTrue();
        result.Street.Should().Be("456 Oak");
    }

    [Fact]
    public async Task GetDefaultByUserIdAsync_WithNoDefault_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", false);
        await _repository.AddAsync(address);

        // Act
        var result = await _repository.GetDefaultByUserIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RemoveDefaultFromAllAsync_ShouldRemoveDefaultFlag()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId, "123 Main", "NYC", "NY", "10001", "USA", true);
        var address2 = UserAddress.Create(userId, "456 Oak", "LA", "CA", "90001", "USA", true);

        await _repository.AddAsync(address1);
        await _repository.AddAsync(address2);

        // Act
        await _repository.RemoveDefaultFromAllAsync(userId);

        // Assert
        var addresses = await _repository.GetByUserIdAsync(userId);
        addresses.Should().AllSatisfy(a => a.IsDefault.Should().BeFalse());
    }

    [Fact]
    public async Task RemoveDefaultFromAllAsync_ShouldOnlyAffectSpecificUser()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();
        
        var address1 = UserAddress.Create(userId1, "123 Main", "NYC", "NY", "10001", "USA", true);
        var address2 = UserAddress.Create(userId2, "456 Oak", "LA", "CA", "90001", "USA", true);

        await _repository.AddAsync(address1);
        await _repository.AddAsync(address2);

        // Act
        await _repository.RemoveDefaultFromAllAsync(userId1);

        // Assert
        var user1Addresses = await _repository.GetByUserIdAsync(userId1);
        var user2Addresses = await _repository.GetByUserIdAsync(userId2);

        user1Addresses[0].IsDefault.Should().BeFalse();
        user2Addresses[0].IsDefault.Should().BeTrue();
    }
}