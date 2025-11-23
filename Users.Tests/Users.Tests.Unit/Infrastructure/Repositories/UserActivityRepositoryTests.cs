// Users.Tests.Unit/Infrastructure/Repositories/UserActivityRepositoryTests.cs
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Infrastructure.Persistence.PostgreSQL;
using Users.Infrastructure.Persistence.PostgreSQL.Repositories;
using Xunit;

namespace Users.Tests.Unit.Infrastructure.Repositories;

public class UserActivityRepositoryTests
{
    private readonly UsersDbContext _context;
    private readonly UserActivityRepository _repository;

    public UserActivityRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UsersDbContext(options);
        _repository = new UserActivityRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddActivityToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity = UserActivity.Create(
            userId,
            "Login",
            "User logged in successfully",
            "192.168.1.1",
            "Mozilla/5.0"
        );

        // Act
        var result = await _repository.AddAsync(activity);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);

        var saved = await _context.UserActivities.FindAsync(activity.Id);
        saved.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnActivitiesForUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var activity1 = UserActivity.Create(userId, "Login", "First login", null, null);
        var activity2 = UserActivity.Create(userId, "Logout", "First logout", null, null);
        var activity3 = UserActivity.Create(Guid.NewGuid(), "Login", "Other user", null, null);

        await _repository.AddAsync(activity1);
        await _repository.AddAsync(activity2);
        await _repository.AddAsync(activity3);

        // Act
        var result = await _repository.GetByUserIdAsync(userId, 1, 10);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(a => a.UserId.Should().Be(userId));
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnActivitiesOrderedByDateDescending()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var activity1 = UserActivity.Create(userId, "Activity1", "First", null, null);
        await Task.Delay(10);
        var activity2 = UserActivity.Create(userId, "Activity2", "Second", null, null);
        await Task.Delay(10);
        var activity3 = UserActivity.Create(userId, "Activity3", "Third", null, null);

        await _repository.AddAsync(activity1);
        await _repository.AddAsync(activity2);
        await _repository.AddAsync(activity3);

        // Act
        var result = await _repository.GetByUserIdAsync(userId, 1, 10);

        // Assert
        result.Should().HaveCount(3);
        result[0].ActivityType.Should().Be("Activity3"); // Más reciente primero
        result[1].ActivityType.Should().Be("Activity2");
        result[2].ActivityType.Should().Be("Activity1");
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldImplementPagination()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        for (int i = 1; i <= 10; i++)
        {
            var activity = UserActivity.Create(
                userId, 
                $"Activity{i}", 
                $"Description {i}", 
                null, 
                null
            );
            await _repository.AddAsync(activity);
        }

        // Act
        var page1 = await _repository.GetByUserIdAsync(userId, 1, 3);
        var page2 = await _repository.GetByUserIdAsync(userId, 2, 3);

        // Assert
        page1.Should().HaveCount(3);
        page2.Should().HaveCount(3);
        page1.Should().NotIntersectWith(page2);
    }

    [Fact]
    public async Task GetCountByUserIdAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        
        await _repository.AddAsync(UserActivity.Create(userId, "A1", "D1", null, null));
        await _repository.AddAsync(UserActivity.Create(userId, "A2", "D2", null, null));
        await _repository.AddAsync(UserActivity.Create(userId, "A3", "D3", null, null));
        await _repository.AddAsync(UserActivity.Create(otherUserId, "A4", "D4", null, null));

        // Act
        var count = await _repository.GetCountByUserIdAsync(userId);

        // Assert
        count.Should().Be(3);
    }

    [Fact]
    public async Task GetCountByUserIdAsync_WithNoActivities_ShouldReturnZero()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var count = await _repository.GetCountByUserIdAsync(userId);

        // Assert
        count.Should().Be(0);
    }

    [Fact]
    public async Task AddAsync_ShouldStoreIpAddressAndUserAgent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity = UserActivity.Create(
            userId,
            "Login",
            "User logged in",
            "192.168.1.100",
            "Chrome/91.0"
        );

        // Act
        await _repository.AddAsync(activity);

        // Assert
        var saved = await _context.UserActivities.FindAsync(activity.Id);
        saved!.IpAddress.Should().Be("192.168.1.100");
        saved.UserAgent.Should().Be("Chrome/91.0");
    }
}