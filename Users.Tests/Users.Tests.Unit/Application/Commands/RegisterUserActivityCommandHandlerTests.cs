// Users.Tests.Unit/Application/Commands/RegisterUserActivityCommandHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class RegisterUserActivityCommandHandlerTests
{
    private readonly Mock<IUserActivityRepository> _activityRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly RegisterUserActivityCommandHandler _handler;

    public RegisterUserActivityCommandHandlerTests()
    {
        _activityRepositoryMock = new Mock<IUserActivityRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new RegisterUserActivityCommandHandler(
            _activityRepositoryMock.Object,
            _userRepositoryMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldRegisterActivity()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        typeof(User).GetProperty("Id")!.SetValue(user, userId);

        var command = new RegisterUserActivityCommand(
            userId,
            "Login",
            "User logged in successfully",
            "192.168.1.1",
            "Mozilla/5.0"
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _activityRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserActivity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserActivity activity, CancellationToken _) => activity);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        
        _activityRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<UserActivity>(a => 
                    a.UserId == userId &&
                    a.ActivityType == "Login" &&
                    a.Description == "User logged in successfully" &&
                    a.IpAddress == "192.168.1.1" &&
                    a.UserAgent == "Mozilla/5.0"
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new RegisterUserActivityCommand(
            userId,
            "Login",
            "User logged in",
            null,
            null
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage($"Usuario con ID {userId} no encontrado");
    }

    [Fact]
    public async Task Handle_WithNullIpAddress_ShouldRegisterActivity()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        typeof(User).GetProperty("Id")!.SetValue(user, userId);

        var command = new RegisterUserActivityCommand(
            userId,
            "PageView",
            "Viewed profile page",
            null,
            null
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _activityRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserActivity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserActivity activity, CancellationToken _) => activity);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        
        _activityRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<UserActivity>(a => 
                    a.IpAddress == null &&
                    a.UserAgent == null
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldReturnActivityId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        typeof(User).GetProperty("Id")!.SetValue(user, userId);

        var command = new RegisterUserActivityCommand(
            userId,
            "Test",
            "Test activity",
            null,
            null
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        UserActivity? capturedActivity = null;
        _activityRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserActivity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserActivity activity, CancellationToken _) => 
            {
                capturedActivity = activity;
                return activity;
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        result.Should().Be(capturedActivity!.Id);
    }

    [Theory]
    [InlineData("Login", "User logged in")]
    [InlineData("Logout", "User logged out")]
    [InlineData("ProfileUpdate", "Updated profile information")]
    [InlineData("PasswordChange", "Changed password")]
    public async Task Handle_WithDifferentActivityTypes_ShouldRegisterCorrectly(
        string activityType, 
        string description)
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create(
            "keycloak-123",
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        typeof(User).GetProperty("Id")!.SetValue(user, userId);

        var command = new RegisterUserActivityCommand(
            userId,
            activityType,
            description,
            "192.168.1.1",
            "Chrome"
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _activityRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserActivity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserActivity activity, CancellationToken _) => activity);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        
        _activityRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<UserActivity>(a => 
                    a.ActivityType == activityType &&
                    a.Description == description
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }
}