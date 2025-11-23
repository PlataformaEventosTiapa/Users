// Users.Tests.Unit/Application/Commands/UpdateUserProfileCommandHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Application.Mappers;
using Users.Domain.Entities;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class UpdateUserProfileCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly UpdateUserProfileCommandHandler _handler;

    public UpdateUserProfileCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _eventBusMock = new Mock<IEventBus>();
        _handler = new UpdateUserProfileCommandHandler(
            _userRepositoryMock.Object,
            _eventBusMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldUpdateProfile()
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

        var command = new UpdateUserProfileCommand(
            userId,
            "Jonathan",
            "Doe Jr",
            "+1234567890",
            "Software Engineer"
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.FirstName.Should().Be("Jonathan");
        result.LastName.Should().Be("Doe Jr");
        result.PhoneNumber.Should().Be("+1234567890");
        result.Bio.Should().Be("Software Engineer");

        _userRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once
        );

        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.IsAny<UserProfileUpdatedEvent>(),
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
        var command = new UpdateUserProfileCommand(
            userId,
            "Jonathan",
            "Doe Jr",
            null,
            null
        );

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
    public async Task Handle_ShouldPublishEvent()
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

        var command = new UpdateUserProfileCommand(
            userId,
            "Jonathan",
            "Doe Jr",
            null,
            null
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _eventBusMock.Verify(
            x => x.PublishAsync(
                It.Is<UserProfileUpdatedEvent>(e =>
                    e.UserId == userId &&
                    e.Username == "john_doe" &&
                    e.Email == "john@example.com" &&
                    e.FirstName == "Jonathan" &&
                    e.LastName == "Doe Jr"
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }
}