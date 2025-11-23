// Users.Tests.Unit/Application/Queries/GetUserPreferencesQueryHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Handlers;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Queries;

public class GetUserPreferencesQueryHandlerTests
{
    private readonly Mock<IUserPreferencesRepository> _repositoryMock;
    private readonly GetUserPreferencesQueryHandler _handler;

    public GetUserPreferencesQueryHandlerTests()
    {
        _repositoryMock = new Mock<IUserPreferencesRepository>();
        _handler = new GetUserPreferencesQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingPreferences_ShouldReturnPreferences()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateCategories(new List<string> { "Music", "Sports" });
        preferences.UpdateInterests(new List<string> { "Rock", "Football" });

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(userId);
        result.FavoriteCategories.Should().Contain("Music");
        result.FavoriteCategories.Should().Contain("Sports");
        result.Interests.Should().Contain("Rock");
        result.Interests.Should().Contain("Football");
    }

    [Fact]
    public async Task Handle_WithNonExistingPreferences_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserPreferences?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnDefaultNotificationSettings()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.EmailNotifications.Should().BeTrue();
        result.PushNotifications.Should().BeTrue();
        result.SmsNotifications.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ShouldReturnDefaultLanguage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PreferredLanguage.Should().Be("es");
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserPreferences?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(
            x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithCustomNotificationSettings_ShouldReturnCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateNotificationSettings(false, true, false);

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.EmailNotifications.Should().BeFalse();
        result.SmsNotifications.Should().BeTrue();
        result.PushNotifications.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WithCustomLanguage_ShouldReturnCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateLanguage("en");

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PreferredLanguage.Should().Be("en");
    }

    [Fact]
    public async Task Handle_WithEmptyCategories_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.FavoriteCategories.Should().BeEmpty();
        result.Interests.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldIncludeTimestamps()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var beforeCreation = DateTime.UtcNow;
        
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateLanguage("en"); // Esto actualiza UpdatedAt

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.CreatedAt.Should().BeOnOrAfter(beforeCreation);
        result.UpdatedAt.Should().NotBeNull();
        result.UpdatedAt.Should().BeOnOrAfter(result.CreatedAt);
    }

    [Fact]
    public async Task Handle_WithMultipleCategories_ShouldReturnAll()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        
        var categories = new List<string> 
        { 
            "Music", "Sports", "Technology", "Travel", "Food" 
        };
        preferences.UpdateCategories(categories);

        var query = new GetUserPreferencesQuery(userId);

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.FavoriteCategories.Should().HaveCount(5);
        result.FavoriteCategories.Should().BeEquivalentTo(categories);
    }
}