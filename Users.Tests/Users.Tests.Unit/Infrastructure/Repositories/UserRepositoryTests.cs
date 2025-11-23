// Users.Tests.Unit/Infrastructure/Repositories/UserRepositoryTests.cs
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Infrastructure.Persistence.PostgreSQL;
using Users.Infrastructure.Persistence.PostgreSQL.Repositories;
using Xunit;

namespace Users.Tests.Unit.Infrastructure.Repositories;

public class UserRepositoryTests
{
    private readonly UsersDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UsersDbContext(options);
        _repository = new UserRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddUserToDatabase()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );

        // Act
        await _repository.AddAsync(user);

        // Assert
        var savedUser = await _context.Users.FindAsync(user.Id);
        savedUser.Should().NotBeNull();
        savedUser!.Username.Value.Should().Be("john_doe");
        savedUser.Email.Value.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingUser_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var result = await _repository.GetByIdAsync(user.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
        result.Username.Value.Should().Be("john_doe");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingUser_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByKeycloakIdAsync_WithExistingUser_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var result = await _repository.GetByKeycloakIdAsync("keycloak-123");

        // Assert
        result.Should().NotBeNull();
        result!.KeycloakId.Should().Be("keycloak-123");
    }

    [Fact]
    public async Task GetByEmailAsync_WithExistingUser_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var result = await _repository.GetByEmailAsync("john@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Email.Value.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldBeCaseInsensitive()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var result = await _repository.GetByEmailAsync("JOHN@EXAMPLE.COM");

        // Assert
        result.Should().NotBeNull();
        result!.Email.Value.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetByUsernameAsync_WithExistingUser_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var result = await _repository.GetByUsernameAsync("john_doe");

        // Assert
        result.Should().NotBeNull();
        result!.Username.Value.Should().Be("john_doe");
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyUser()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        user.UpdateProfile("Jonathan", "Doe Jr", null, "Updated bio");
        await _repository.UpdateAsync(user);

        // Assert
        var updatedUser = await _repository.GetByIdAsync(user.Id);
        updatedUser!.FirstName.Should().Be("Jonathan");
        updatedUser.LastName.Should().Be("Doe Jr");
        updatedUser.Bio.Should().Be("Updated bio");
        updatedUser.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        // Arrange
        var user1 = User.Create("kc-1", "user1", "user1@example.com", "User", "One");
        var user2 = User.Create("kc-2", "user2", "user2@example.com", "User", "Two");
        var user3 = User.Create("kc-3", "user3", "user3@example.com", "User", "Three");

        await _repository.AddAsync(user1);
        await _repository.AddAsync(user2);
        await _repository.AddAsync(user3);

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Should().Contain(u => u.Username.Value == "user1");
        result.Should().Contain(u => u.Username.Value == "user2");
        result.Should().Contain(u => u.Username.Value == "user3");
    }

    [Fact]
    public async Task ExistsByEmailAsync_WithExistingEmail_ShouldReturnTrue()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var exists = await _repository.ExistsByEmailAsync("john@example.com");

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByEmailAsync_WithNonExistingEmail_ShouldReturnFalse()
    {
        // Act
        var exists = await _repository.ExistsByEmailAsync("nonexistent@example.com");

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task ExistsByUsernameAsync_WithExistingUsername_ShouldReturnTrue()
    {
        // Arrange
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        await _repository.AddAsync(user);

        // Act
        var exists = await _repository.ExistsByUsernameAsync("john_doe");

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByUsernameAsync_WithNonExistingUsername_ShouldReturnFalse()
    {
        // Act
        var exists = await _repository.ExistsByUsernameAsync("nonexistent_user");

        // Assert
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnCorrectPage()
    {
        // Arrange
        for (int i = 1; i <= 10; i++)
        {
            var user = User.Create(
                $"kc-{i}",
                $"user{i}",
                $"user{i}@example.com",
                "User",
                $"{i}"
            );
            await _repository.AddAsync(user);
        }

        // Act
        var page1 = await _repository.GetPagedAsync(1, 3);
        var page2 = await _repository.GetPagedAsync(2, 3);

        // Assert
        page1.Should().HaveCount(3);
        page2.Should().HaveCount(3);
        page1.Should().NotContain(page2);
    }
}