// Users.Tests.Unit/Infrastructure/Repositories/UserPreferencesRepositoryTests.cs
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Infrastructure.Persistence.PostgreSQL;
using Users.Infrastructure.Persistence.PostgreSQL.Repositories;
using Xunit;

namespace Users.Tests.Unit.Infrastructure.Repositories;

public class UserPreferencesRepositoryTests
{
    private readonly UsersDbContext _context;
    private readonly UserPreferencesRepository _repository;

    public UserPreferencesRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UsersDbContext(options);
        _repository = new UserPreferencesRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddPreferencesToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        // Act
        await _repository.AddAsync(preferences);

        // Assert
        var saved = await _context.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId);
        saved.Should().NotBeNull();
        saved!.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task GetByUserIdAsync_WithExistingPreferences_ShouldReturnPreferences()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        await _repository.AddAsync(preferences);

        // Act
        var result = await _repository.GetByUserIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task GetByUserIdAsync_WithNonExistingPreferences_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var result = await _repository.GetByUserIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyPreferences()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        await _repository.AddAsync(preferences);

        preferences.UpdateCategories(new List<string> { "Music", "Sports" });
        preferences.UpdateInterests(new List<string> { "Rock", "Football" });

        // Act
        await _repository.UpdateAsync(preferences);

        // Assert
        var updated = await _repository.GetByUserIdAsync(userId);
        updated!.FavoriteCategories.Should().Contain("Music");
        updated.FavoriteCategories.Should().Contain("Sports");
        updated.Interests.Should().Contain("Rock");
        updated.Interests.Should().Contain("Football");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateNotificationSettings()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        await _repository.AddAsync(preferences);

        preferences.UpdateNotificationSettings(false, true, false);

        // Act
        await _repository.UpdateAsync(preferences);

        // Assert
        var updated = await _repository.GetByUserIdAsync(userId);
        updated!.EmailNotifications.Should().BeFalse();
        updated.SmsNotifications.Should().BeTrue();
        updated.PushNotifications.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateLanguage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        await _repository.AddAsync(preferences);

        preferences.UpdateLanguage("en");

        // Act
        await _repository.UpdateAsync(preferences);

        // Assert
        var updated = await _repository.GetByUserIdAsync(userId);
        updated!.PreferredLanguage.Should().Be("en");
    }

    [Fact]
    public async Task UpdateAsync_ShouldSetUpdatedAtTimestamp()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        await _repository.AddAsync(preferences);

        var beforeUpdate = DateTime.UtcNow;
        preferences.UpdateLanguage("en");

        // Act
        await _repository.UpdateAsync(preferences);

        // Assert
        var updated = await _repository.GetByUserIdAsync(userId);
        updated!.UpdatedAt.Should().NotBeNull();
        updated.UpdatedAt.Should().BeOnOrAfter(beforeUpdate);
    }
}