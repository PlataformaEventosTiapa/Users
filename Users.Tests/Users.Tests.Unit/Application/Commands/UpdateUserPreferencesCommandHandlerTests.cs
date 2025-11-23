// Users.Tests.Unit/Application/Commands/UpdateUserPreferencesCommandHandlerTests.cs
using FluentAssertions;
using FluentValidation;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class UpdateUserPreferencesCommandHandlerTests
{
    private readonly Mock<IUserPreferencesRepository> _repositoryMock;
    private readonly UpdateUserPreferencesCommandHandler _handler;

    public UpdateUserPreferencesCommandHandlerTests()
    {
        _repositoryMock = new Mock<IUserPreferencesRepository>();
        _handler = new UpdateUserPreferencesCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingPreferences_ShouldUpdatePreferences()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var command = new UpdateUserPreferencesCommand(
            userId,
            new List<string> { "Music", "Sports" },
            new List<string> { "Rock", "Football" },
            true,
            false,
            true,
            "en"
        );

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        _repositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        preferences.FavoriteCategories.Should().BeEquivalentTo(new List<string> { "Music", "Sports" });
        preferences.Interests.Should().BeEquivalentTo(new List<string> { "Rock", "Football" });
        preferences.EmailNotifications.Should().BeTrue();
        preferences.SmsNotifications.Should().BeFalse();
        preferences.PushNotifications.Should().BeTrue();
        preferences.PreferredLanguage.Should().Be("en");

        _repositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNonExistingPreferences_ShouldCreateAndUpdate()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var command = new UpdateUserPreferencesCommand(
            userId,
            new List<string> { "Technology" },
            new List<string> { "Programming" },
            true,
            true,
            true,
            "es"
        );

        // Primera llamada devuelve null (no existen preferencias)
        _repositoryMock
            .SetupSequence(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserPreferences?)null)  // Primera llamada
            .ReturnsAsync(UserPreferences.CreateDefault(userId));  // Segunda llamada después de AddAsync

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()),
            Times.Once
        );

        _repositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNullCategories_ShouldNotUpdateCategories()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);
        preferences.UpdateCategories(new List<string> { "Original" });

        var command = new UpdateUserPreferencesCommand(
            userId,
            null, // No actualizar categorías
            new List<string> { "Interest1" },
            true,
            false,
            true,
            "en"
        );

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        preferences.FavoriteCategories.Should().Contain("Original");
    }

    [Fact]
    public async Task Handle_WithPartialNotificationSettings_ShouldUpdateOnlyProvided()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var command = new UpdateUserPreferencesCommand(
            userId,
            null,
            null,
            true, // Solo email
            null, // No cambiar SMS
            null, // No cambiar Push
            null
        );

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        preferences.EmailNotifications.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryUpdateOnce()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var preferences = UserPreferences.CreateDefault(userId);

        var command = new UpdateUserPreferencesCommand(
            userId,
            new List<string> { "Test" },
            null,
            null,
            null,
            null,
            null
        );

        _repositoryMock
            .Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(preferences);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<UserPreferences>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}