// Users.Tests.Unit/Application/Validators/ChangeUserRoleCommandValidatorTests.cs
using FluentAssertions;
using FluentValidation;
using Users.Application.Commands;
using Xunit;

namespace Users.Tests.Unit.Application.Validators;

// Primero, necesitamos crear el validator
public class ChangeUserRoleCommandValidator : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID de usuario es requerido");

        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("El nombre del rol es requerido")
            .MaximumLength(50).WithMessage("El nombre del rol no puede exceder 50 caracteres")
            .Must(BeAValidRole).WithMessage("El rol especificado no es válido");
    }

    private bool BeAValidRole(string roleName)
    {
        var validRoles = new[] { "Usuario", "Organizador", "Administrador", "Soporte" };
        return validRoles.Contains(roleName);
    }
}

public class ChangeUserRoleCommandValidatorTests
{
    private readonly ChangeUserRoleCommandValidator _validator;

    public ChangeUserRoleCommandValidatorTests()
    {
        _validator = new ChangeUserRoleCommandValidator();
    }

    [Theory]
    [InlineData("Usuario")]
    [InlineData("Organizador")]
    [InlineData("Administrador")]
    [InlineData("Soporte")]
    public void Validate_WithValidRole_ShouldSucceed(string roleName)
    {
        // Arrange
        var command = new ChangeUserRoleCommand(Guid.NewGuid(), roleName);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithEmptyUserId_ShouldFail()
    {
        // Arrange
        var command = new ChangeUserRoleCommand(Guid.Empty, "Usuario");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "UserId" &&
            e.ErrorMessage == "El ID de usuario es requerido");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WithEmptyRoleName_ShouldFail(string? emptyRoleName)
    {
        // Arrange
        var command = new ChangeUserRoleCommand(Guid.NewGuid(), emptyRoleName!);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "RoleName" &&
            e.ErrorMessage == "El nombre del rol es requerido");
    }

    [Fact]
    public void Validate_WithTooLongRoleName_ShouldFail()
    {
        // Arrange
        var longRoleName = new string('a', 51);
        var command = new ChangeUserRoleCommand(Guid.NewGuid(), longRoleName);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "RoleName" &&
            e.ErrorMessage.Contains("no puede exceder 50 caracteres"));
    }

    [Theory]
    [InlineData("InvalidRole")]
    [InlineData("SuperAdmin")]
    [InlineData("Guest")]
    [InlineData("Moderator")]
    public void Validate_WithInvalidRole_ShouldFail(string invalidRole)
    {
        // Arrange
        var command = new ChangeUserRoleCommand(Guid.NewGuid(), invalidRole);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "RoleName" &&
            e.ErrorMessage == "El rol especificado no es válido");
    }

    [Fact]
    public void Validate_WithMultipleErrors_ShouldReturnAllErrors()
    {
        // Arrange
        var command = new ChangeUserRoleCommand(Guid.Empty, "");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void Validate_RoleName_IsCaseSensitive()
    {
        // Arrange
        var command1 = new ChangeUserRoleCommand(Guid.NewGuid(), "usuario"); // lowercase
        var command2 = new ChangeUserRoleCommand(Guid.NewGuid(), "USUARIO"); // uppercase

        // Act
        var result1 = _validator.Validate(command1);
        var result2 = _validator.Validate(command2);

        // Assert
        result1.IsValid.Should().BeFalse(); // debe fallar
        result2.IsValid.Should().BeFalse(); // debe fallar
    }
}