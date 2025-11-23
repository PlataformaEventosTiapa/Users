// Users.Tests.Unit/Domain/ValueObjects/UsernameTests.cs
using Users.Domain.Exceptions;
using Users.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.ValueObjects;

public class UsernameTests
{
    [Theory]
    [InlineData("john_doe")]
    [InlineData("user123")]
    [InlineData("test-user")]
    [InlineData("abc")]
    [InlineData("a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6q7r8s9t0u1v2w3x4")]
    [InlineData("USER_NAME")]
    [InlineData("test123")]
    public void Create_WithValidUsername_ShouldSucceed(string validUsername)
    {
        // Act
        var username = Username.Create(validUsername);

        // Assert
        username.Should().NotBeNull();
        username.Value.Should().Be(validUsername);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyUsername_ShouldThrowException(string? emptyUsername)
    {
        // Act
        Action act = () => Username.Create(emptyUsername!);

        // Assert
        act.Should().Throw<InvalidUsernameException>()
            .WithMessage("El nombre de usuario no puede estar vacío.");
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("a")]
    public void Create_WithTooShortUsername_ShouldThrowException(string shortUsername)
    {
        // Act
        Action act = () => Username.Create(shortUsername);

        // Assert
        act.Should().Throw<InvalidUsernameException>()
            .WithMessage("El nombre de usuario debe tener al menos 3 caracteres.");
    }

    [Fact]
    public void Create_WithTooLongUsername_ShouldThrowException()
    {
        // Arrange
        var longUsername = new string('a', 51);

        // Act
        Action act = () => Username.Create(longUsername);

        // Assert
        act.Should().Throw<InvalidUsernameException>()
            .WithMessage("El nombre de usuario no puede exceder 50 caracteres.");
    }

    [Theory]
    [InlineData("user name")]
    [InlineData("user@name")]
    [InlineData("user#name")]
    [InlineData("user$name")]
    [InlineData("user.name")]
    [InlineData("userñame")]
    [InlineData("user!name")]
    [InlineData("user%name")]
    public void Create_WithInvalidCharacters_ShouldThrowException(string invalidUsername)
    {
        // Act
        Action act = () => Username.Create(invalidUsername);

        // Assert
        act.Should().Throw<InvalidUsernameException>()
            .WithMessage("El nombre de usuario solo puede contener letras, números, guiones y guiones bajos.");
    }

    [Fact]
    public void Create_ShouldTrimWhitespace()
    {
        // Arrange
        var usernameWithSpaces = "  john_doe  ";

        // Act
        var username = Username.Create(usernameWithSpaces);

        // Assert
        username.Value.Should().Be("john_doe");
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var username1 = Username.Create("john_doe");
        var username2 = Username.Create("john_doe");

        // Act & Assert
        username1.Should().Be(username2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var username1 = Username.Create("john_doe");
        var username2 = Username.Create("jane_smith");

        // Act & Assert
        username1.Should().NotBe(username2);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var username = Username.Create("john_doe");

        // Act
        var result = username.ToString();

        // Assert
        result.Should().Be("john_doe");
    }

    [Fact]
    public void ImplicitConversion_ToString_ShouldWork()
    {
        // Arrange
        var username = Username.Create("john_doe");

        // Act
        string usernameString = username;

        // Assert
        usernameString.Should().Be("john_doe");
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var username1 = Username.Create("john_doe");
        var username2 = Username.Create("john_doe");

        // Act & Assert
        username1.GetHashCode().Should().Be(username2.GetHashCode());
    }
}