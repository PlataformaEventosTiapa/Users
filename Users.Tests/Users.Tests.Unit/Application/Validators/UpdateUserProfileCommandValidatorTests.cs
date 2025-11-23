// Users.Tests.Unit/Application/Validators/UpdateUserProfileCommandValidatorTests.cs
using FluentAssertions;
using Users.Application.Commands;
using Users.Application.Validators;
using Xunit;

namespace Users.Tests.Unit.Application.Validators;

public class UpdateUserProfileCommandValidatorTests
{
    private readonly UpdateUserProfileCommandValidator _validator;

    public UpdateUserProfileCommandValidatorTests()
    {
        _validator = new UpdateUserProfileCommandValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            "Doe",
            "+1234567890",
            "Software Engineer"
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WithEmptyFirstName_ShouldFail(string? emptyFirstName)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            emptyFirstName!,
            "Doe",
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "FirstName" &&
            e.ErrorMessage == "El nombre es requerido"
        );
    }

    [Fact]
    public void Validate_WithTooLongFirstName_ShouldFail()
    {
        // Arrange
        var longName = new string('a', 101);
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            longName,
            "Doe",
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "FirstName" &&
            e.ErrorMessage.Contains("no puede exceder 100 caracteres")
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WithEmptyLastName_ShouldFail(string? emptyLastName)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            emptyLastName!,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "LastName" &&
            e.ErrorMessage == "El apellido es requerido"
        );
    }

    [Theory]
    [InlineData("abc")]             // Letras
    [InlineData("+1")]              // Muy corto
    [InlineData("+0234567890")]     // Empieza con 0
    public void Validate_WithInvalidPhoneNumber_ShouldFail(string invalidPhone)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            "Doe",
            invalidPhone,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "PhoneNumber" &&
            e.ErrorMessage.Contains("no es válido")
        );
    }

    [Theory]
    [InlineData("+1234567890")]
    [InlineData("+584121234567")]
    public void Validate_WithValidPhoneNumber_ShouldSucceed(string validPhone)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            "Doe",
            validPhone,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithTooLongBio_ShouldFail()
    {
        // Arrange
        var longBio = new string('a', 501);
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            "Doe",
            null,
            longBio
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Bio" &&
            e.ErrorMessage.Contains("no puede exceder 500 caracteres")
        );
    }

    [Fact]
    public void Validate_WithNullOptionalFields_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            Guid.NewGuid(),
            "John",
            "Doe",
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}