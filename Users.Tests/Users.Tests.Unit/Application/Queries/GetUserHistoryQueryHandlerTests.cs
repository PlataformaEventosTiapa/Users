// Users.Tests.Unit/Application/Queries/GetUserHistoryQueryHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Handlers;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Queries;

public class GetUserHistoryQueryHandlerTests
{
    private readonly Mock<IUserActivityRepository> _activityRepositoryMock;
    private readonly GetUserHistoryQueryHandler _handler;

    public GetUserHistoryQueryHandlerTests()
    {
        _activityRepositoryMock = new Mock<IUserActivityRepository>();
        _handler = new GetUserHistoryQueryHandler(_activityRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithActivities_ShouldReturnUserHistory()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var activity1 = UserActivity.Create(userId, "Login", "User logged in", "192.168.1.1", "Chrome");
        var activity2 = UserActivity.Create(userId, "ProfileUpdate", "Updated profile", "192.168.1.1", "Chrome");
        var activity3 = UserActivity.Create(userId, "Logout", "User logged out", "192.168.1.1", "Chrome");

        var activities = new List<UserActivity> { activity1, activity2, activity3 };

        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activities);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(a => a.ActivityType == "Login");
        result.Should().Contain(a => a.ActivityType == "ProfileUpdate");
        result.Should().Contain(a => a.ActivityType == "Logout");
    }

    [Fact]
    public async Task Handle_WithNoActivities_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserActivity>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldMapAllActivityProperties()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activityId = Guid.NewGuid();
        
        var activity = UserActivity.Create(
            userId,
            "Login",
            "User logged in successfully",
            "192.168.1.100",
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64)"
        );
        typeof(UserActivity).GetProperty("Id")!.SetValue(activity, activityId);

        var activities = new List<UserActivity> { activity };
        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activities);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        
        var dto = result.First();
        dto.Id.Should().Be(activityId);
        dto.UserId.Should().Be(userId);
        dto.ActivityType.Should().Be("Login");
        dto.Description.Should().Be("User logged in successfully");
        dto.IpAddress.Should().Be("192.168.1.100");
        dto.UserAgent.Should().Be("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        dto.OccurredAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_WithPagination_ShouldUseCorrectParameters()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserHistoryQuery(userId, 2, 25);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 2, 25, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserActivity>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _activityRepositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, 2, 25, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithDefaultPagination_ShouldUseDefaults()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserHistoryQuery(userId); // Usa valores por defecto

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserActivity>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _activityRepositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserActivity>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _activityRepositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNullIpAndUserAgent_ShouldMapCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activity = UserActivity.Create(userId, "PageView", "Viewed page", null, null);
        var activities = new List<UserActivity> { activity };
        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activities);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result[0].IpAddress.Should().BeNull();
        result[0].UserAgent.Should().BeNull();
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 20)]
    [InlineData(5, 50)]
    public async Task Handle_WithDifferentPageSizes_ShouldUseCorrectValues(int pageNumber, int pageSize)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserHistoryQuery(userId, pageNumber, pageSize);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, pageNumber, pageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<UserActivity>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _activityRepositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, pageNumber, pageSize, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithManyActivities_ShouldReturnAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var activities = new List<UserActivity>();
        
        for (int i = 1; i <= 50; i++)
        {
            activities.Add(UserActivity.Create(
                userId, 
                $"Activity{i}", 
                $"Description {i}", 
                "192.168.1.1", 
                "Chrome"
            ));
        }

        var query = new GetUserHistoryQuery(userId, 1, 50);

        _activityRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, 1, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(activities);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(50);
    }
}