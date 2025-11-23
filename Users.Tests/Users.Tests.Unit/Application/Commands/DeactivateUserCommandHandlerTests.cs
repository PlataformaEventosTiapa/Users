// Users.Tests.Unit/Application/Commands/DeactivateUserCommandHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Domain.Entities;
using Users.Domain.Enums;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class DeactivateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly DeactivateUserCommandHandler _handler;

    public DeactivateUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _eventBusMock = new Mock<IEventBus>();
        _handler = new DeactivateUserCommandHandler(
            _userRepositoryMock.Object,
            _eventBusMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithExistingUser_ShouldDeactivateUser()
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

        var command = new DeactivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.Status.Should().Be(UserStatus.Inactive);
        
        _userRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once
        );

        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.IsAny<UserDeactivatedEvent>(),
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
        var command = new DeactivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UserNotFoundException>()
            .WithMessage($"Usuario con ID {userId} no encontrado");
    }

    [Fact]
    public async Task Handle_ShouldPublishEventWithCorrectData()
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

        var command = new DeactivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.Is<UserDeactivatedEvent>(e =>
                    e.UserId == userId &&
                    e.Username == "john_doe" &&
                    e.DeactivatedAt <= DateTime.UtcNow
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldUpdateUserStatus()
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

        user.Status.Should().Be(UserStatus.Active);

        var command = new DeactivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.Status.Should().Be(UserStatus.Inactive);
    }
}