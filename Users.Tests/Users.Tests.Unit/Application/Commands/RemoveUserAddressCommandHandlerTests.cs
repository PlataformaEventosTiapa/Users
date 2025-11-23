// Users.Tests.Unit/Application/Commands/RemoveUserAddressCommandHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Commands;
using Users.Application.Handlers;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Commands;

public class RemoveUserAddressCommandHandlerTests
{
    private readonly Mock<IUserAddressRepository> _addressRepositoryMock;
    private readonly RemoveUserAddressCommandHandler _handler;

    public RemoveUserAddressCommandHandlerTests()
    {
        _addressRepositoryMock = new Mock<IUserAddressRepository>();
        _handler = new RemoveUserAddressCommandHandler(_addressRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidAddress_ShouldRemoveAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false
        );
        typeof(UserAddress).GetProperty("Id")!.SetValue(address, addressId);

        var command = new RemoveUserAddressCommand(userId, addressId);

        _addressRepositoryMock
            .Setup(x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        _addressRepositoryMock
            .Setup(x => x.RemoveAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.RemoveAsync(address, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithNonExistentAddress_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var command = new RemoveUserAddressCommand(userId, addressId);

        _addressRepositoryMock
            .Setup(x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserAddress?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage($"Dirección con ID {addressId} no encontrada");
    }

    [Fact]
    public async Task Handle_WithAddressBelongingToOtherUser_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        
        var address = UserAddress.Create(
            otherUserId, // Dirección de otro usuario
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false
        );
        typeof(UserAddress).GetProperty("Id")!.SetValue(address, addressId);

        var command = new RemoveUserAddressCommand(userId, addressId);

        _addressRepositoryMock
            .Setup(x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("No tienes permiso para eliminar esta dirección");
    }

    [Fact]
    public async Task Handle_ShouldCallGetByIdOnce()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            false
        );
        typeof(UserAddress).GetProperty("Id")!.SetValue(address, addressId);

        var command = new RemoveUserAddressCommand(userId, addressId);

        _addressRepositoryMock
            .Setup(x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        _addressRepositoryMock
            .Setup(x => x.RemoveAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_WithDefaultAddress_ShouldRemoveSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        
        var address = UserAddress.Create(
            userId,
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA",
            true // Dirección default
        );
        typeof(UserAddress).GetProperty("Id")!.SetValue(address, addressId);

        var command = new RemoveUserAddressCommand(userId, addressId);

        _addressRepositoryMock
            .Setup(x => x.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        _addressRepositoryMock
            .Setup(x => x.RemoveAsync(It.IsAny<UserAddress>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _addressRepositoryMock.Verify(
            x => x.RemoveAsync(
                It.Is<UserAddress>(a => a.IsDefault == true),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }
}