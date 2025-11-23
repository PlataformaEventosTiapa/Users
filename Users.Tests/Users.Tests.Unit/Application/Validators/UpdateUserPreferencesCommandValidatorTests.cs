// Users.Tests.Unit/Application/Validators/UpdateUserPreferencesCommandValidatorTests.cs
using FluentAssertions;
using FluentValidation;
using Users.Application.Commands;
using Xunit;

namespace Users.Tests.Unit.Application.Validators;

// Primero, crear el validator
public class UpdateUserPreferencesCommandValidator : AbstractValidator<UpdateUserPreferencesCommand>
{
    public UpdateUserPreferencesCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("El ID de usuario es requerido");

        RuleFor(x => x.FavoriteCategories)
            .Must(categories => categories == null || categories.Count <= 20)
            .WithMessage("No puede tener más de 20 categorías favoritas");

        RuleFor(x => x.Interests)
            .Must(interests => interests == null || interests.Count <= 30)
            .WithMessage("No puede tener más de 30 intereses");

        RuleFor(x => x.PreferredLanguage)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.PreferredLanguage))
            .WithMessage("El código de idioma no puede exceder 10 caracteres");
    }
}

public class UpdateUserPreferencesCommandValidatorTests
{
    private readonly UpdateUserPreferencesCommandValidator _validator;

    public UpdateUserPreferencesCommandValidatorTests()
    {
        _validator = new UpdateUserPreferencesCommandValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            new List<string> { "Music", "Sports" },
            new List<string> { "Rock", "Football" },
            true,
            false,
            true,
            "es"
        );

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
        var command = new UpdateUserPreferencesCommand(
            Guid.Empty,
            null,
            null,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "UserId" &&
            e.ErrorMessage == "El ID de usuario es requerido");
    }

    [Fact]
    public void Validate_WithNullOptionalFields_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            null,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithTooManyCategories_ShouldFail()
    {
        // Arrange
        var tooManyCategories = Enumerable.Range(1, 21)
            .Select(i => $"Category{i}")
            .ToList();

        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            tooManyCategories,
            null,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "FavoriteCategories" &&
            e.ErrorMessage == "No puede tener más de 20 categorías favoritas");
    }

    [Fact]
    public void Validate_WithExactly20Categories_ShouldSucceed()
    {
        // Arrange
        var exactlyTwentyCategories = Enumerable.Range(1, 20)
            .Select(i => $"Category{i}")
            .ToList();

        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            exactlyTwentyCategories,
            null,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithTooManyInterests_ShouldFail()
    {
        // Arrange
        var tooManyInterests = Enumerable.Range(1, 31)
            .Select(i => $"Interest{i}")
            .ToList();

        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            tooManyInterests,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Interests" &&
            e.ErrorMessage == "No puede tener más de 30 intereses");
    }

    [Fact]
    public void Validate_WithExactly30Interests_ShouldSucceed()
    {
        // Arrange
        var exactlyThirtyInterests = Enumerable.Range(1, 30)
            .Select(i => $"Interest{i}")
            .ToList();

        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            exactlyThirtyInterests,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithTooLongLanguageCode_ShouldFail()
    {
        // Arrange
        var longLanguageCode = new string('a', 11);
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            null,
            null,
            null,
            null,
            longLanguageCode
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "PreferredLanguage" &&
            e.ErrorMessage.Contains("no puede exceder 10 caracteres"));
    }

    [Theory]
    [InlineData("es")]
    [InlineData("en")]
    [InlineData("fr")]
    [InlineData("de")]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    public void Validate_WithValidLanguageCodes_ShouldSucceed(string languageCode)
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            null,
            null,
            null,
            null,
            languageCode
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyCategories_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            new List<string>(),
            null,
            null,
            null,
            null,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithAllNotificationSettings_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            null,
            true,
            true,
            true,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithMixedNotificationSettings_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserPreferencesCommand(
            Guid.NewGuid(),
            null,
            null,
            true,
            false,
            true,
            null
        );

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}