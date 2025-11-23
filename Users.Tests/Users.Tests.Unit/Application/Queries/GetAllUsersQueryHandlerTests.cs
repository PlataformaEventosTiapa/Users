// Users.Tests.Unit/Application/Queries/GetAllUsersQueryHandlerTests.cs
using FluentAssertions;
using Moq;
using Users.Application.Handlers;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Xunit;

namespace Users.Tests.Unit.Application.Queries;

public class GetAllUsersQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly GetAllUsersQueryHandler _handler;

    public GetAllUsersQueryHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _handler = new GetAllUsersQueryHandler(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithUsers_ShouldReturnAllUsers()
    {
        // Arrange
        var user1 = User.Create("kc-1", "user1", "user1@example.com", "User", "One");
        var user2 = User.Create("kc-2", "user2", "user2@example.com", "User", "Two");
        var user3 = User.Create("kc-3", "user3", "user3@example.com", "User", "Three");

        var users = new List<User> { user1, user2, user3 };

        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(u => u.Username == "user1");
        result.Should().Contain(u => u.Username == "user2");
        result.Should().Contain(u => u.Username == "user3");
    }

    [Fact]
    public async Task Handle_WithNoUsers_ShouldReturnEmptyList()
    {
        // Arrange
        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnListDto()
    {
        // Arrange
        var user = User.Create("kc-1", "john_doe", "john@example.com", "John", "Doe");
        var users = new List<User> { user };

        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        
        var dto = result.First();
        dto.Username.Should().Be("john_doe");
        dto.Email.Should().Be("john@example.com");
        dto.FirstName.Should().Be("John");
        dto.LastName.Should().Be("Doe");
        dto.Status.Should().Be("Active");
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryOnce()
    {
        // Arrange
        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _userRepositoryMock.Verify(
            x => x.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ShouldMapAllUserProperties()
    {
        // Arrange
        var user1 = User.Create("kc-1", "user1", "user1@example.com", "First", "User");
        var user2 = User.Create("kc-2", "user2", "user2@example.com", "Second", "User");

        user1.Deactivate(); // Usuario inactivo
        
        var users = new List<User> { user1, user2 };

        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        
        var inactiveUser = result.First(u => u.Username == "user1");
        inactiveUser.Status.Should().Be("Inactive");
        
        var activeUser = result.First(u => u.Username == "user2");
        activeUser.Status.Should().Be("Active");
    }

    [Fact]
    public async Task Handle_WithManyUsers_ShouldReturnAll()
    {
        // Arrange
        var users = new List<User>();
        for (int i = 1; i <= 100; i++)
        {
            users.Add(User.Create($"kc-{i}", $"user{i}", $"user{i}@example.com", "User", $"{i}"));
        }

        var query = new GetAllUsersQuery();

        _userRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(100);
    }
}