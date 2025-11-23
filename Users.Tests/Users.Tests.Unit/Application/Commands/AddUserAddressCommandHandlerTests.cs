// Users.Tests.Unit/Application/Commands/AddUserAddressCommandHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class AddUserAddressCommandHandlerTests
{
    private readonly Mock<IUserAddressRepository> _addressRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly AddUserAddressCommandHandler _handler;

    public AddUserAddressCommandHandlerTests()
    {
        _addressRepositoryMock = new Mock<IUserAddressRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new AddUserAddressCommandHandler(
            _addressRepositoryMock.Object,
            _userRepositoryMock.Object
        );
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldAddAddress()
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

        var command = new AddUserAddressCommand(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAddress address, CancellationToken _) => address);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);
        result.Street.Should().Be("123 Main St");
        result.City.Should().Be("New York");
        result.State.Should().Be("NY");
        result.PostalCode.Should().Be("10001");
        result.Country.Should().Be("USA");
        result.IsDefault.Should().BeFalse();

        _addressRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNonExistentUser_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new AddUserAddressCommand(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false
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
    public async Task Handle_WithDefaultAddress_ShouldRemoveOtherDefaults()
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

        var command = new AddUserAddressCommand(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            true 
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _addressRepositoryMock
            .Setup(x => x.RemoveDefaultFromAllAsync(userId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAddress address, CancellationToken _) => address);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.RemoveDefaultFromAllAsync(userId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNonDefaultAddress_ShouldNotRemoveOtherDefaults()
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

        var command = new AddUserAddressCommand(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false // No es default
        );

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _addressRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAddress address, CancellationToken _) => address);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.RemoveDefaultFromAllAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}