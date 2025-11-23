// Users.Tests.Unit/Application/Commands/ActivateUserCommandHandlerTests.cs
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

public class ActivateUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly ActivateUserCommandHandler _handler;

    public ActivateUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _eventBusMock = new Mock<IEventBus>();
        _handler = new ActivateUserCommandHandler(
            _userRepositoryMock.Object,
            _eventBusMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithExistingInactiveUser_ShouldActivateUser()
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
        user.Deactivate();

        var command = new ActivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.Status.Should().Be(UserStatus.Active);
        
        _userRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once
        );

        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.IsAny<UserActivatedEvent>(),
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
        var command = new ActivateUserCommand(userId);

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
        user.Deactivate();

        var command = new ActivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.Is<UserActivatedEvent>(e =>
                    e.UserId == userId &&
                    e.Username == "john_doe" &&
                    e.ActivatedAt <= DateTime.UtcNow
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldChangeStatusFromInactiveToActive()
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
        user.Deactivate();

        user.Status.Should().Be(UserStatus.Inactive);

        var command = new ActivateUserCommand(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        user.Status.Should().Be(UserStatus.Active);
    }
}