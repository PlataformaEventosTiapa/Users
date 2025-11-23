// Users.Tests.Unit/Application/Queries/GetCurrentUserQueryHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Handlers;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Queries;

public class GetCurrentUserQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetCurrentUserQueryHandler _handler;

    public GetCurrentUserQueryHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetCurrentUserQueryHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingKeycloakId_ShouldReturnUserDto()
    {
        // Arrange
        var keycloakId = "keycloak-123";
        var user = User.Create(
            keycloakId,
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );

        var query = new GetCurrentUserQuery(keycloakId);

        _userRepositoryMock
            .Setup(x => x.GetByKeycloakIdAsync(keycloakId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.KeycloakId.Should().Be(keycloakId);
        result.Username.Should().Be("john_doe");
        result.Email.Should().Be("john@example.com");
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task Handle_WithNonExistingKeycloakId_ShouldReturnNull()
    {
        // Arrange
        var keycloakId = "nonexistent-keycloak-id";
        var query = new GetCurrentUserQuery(keycloakId);

        _userRepositoryMock
            .Setup(x => x.GetByKeycloakIdAsync(keycloakId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var keycloakId = "keycloak-123";
        var query = new GetCurrentUserQuery(keycloakId);

        _userRepositoryMock
            .Setup(x => x.GetByKeycloakIdAsync(keycloakId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _userRepositoryMock.Verify(
            x => x.GetByKeycloakIdAsync(keycloakId, It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldMapAllUserProperties()
    {
        // Arrange
        var keycloakId = "keycloak-123";
        var user = User.Create(
            keycloakId,
            "john_doe",
            "john@example.com",
            "John",
            "Doe"
        );
        user.UpdateProfile("John", "Doe", "+1234567890", "Software Engineer");

        var query = new GetCurrentUserQuery(keycloakId);

        _userRepositoryMock
            .Setup(x => x.GetByKeycloakIdAsync(keycloakId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.PhoneNumber.Should().Be("+1234567890");
        result.Bio.Should().Be("Software Engineer");
        result.Status.Should().Be("Active");
    }
}