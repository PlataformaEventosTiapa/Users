// Users.Tests.Unit/Domain/ValueObjects/PhoneNumberTests.cs
using Users.Domain.Exceptions;
using Users.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Users.Tests.Unit.Domain.ValueObjects;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("+1234567890")]
    [InlineData("+12345678901234")]
    [InlineData("+999999999999")]
    [InlineData("+12")]
    [InlineData("+584121234567")]
    public void Create_WithValidPhoneNumber_ShouldSucceed(string validPhone)
    {
        // Act
        var phoneNumber = PhoneNumber.Create(validPhone);

        // Assert
        phoneNumber.Should().NotBeNull();
        phoneNumber.Value.Should().Be(validPhone);
    }

    [Theory]
    [InlineData("+0234567890")]     // Empieza con 0
    [InlineData("+1")]              // Muy corto
    [InlineData("+1234567890123456")] // Muy largo (>15 dígitos)
    [InlineData("abc")]             // Letras
    [InlineData("+123abc")]         // Letras con +
    public void Create_WithInvalidFormat_ShouldThrowException(string invalidPhone)
    {
        // Act
        Action act = () => PhoneNumber.Create(invalidPhone);

        // Assert
        act.Should().Throw<InvalidPhoneNumberException>()
            .WithMessage($"El número de teléfono '{invalidPhone}' no es válido.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyPhoneNumber_ShouldThrowException(string? emptyPhone)
    {
        // Act
        Action act = () => PhoneNumber.Create(emptyPhone!);

        // Assert
        act.Should().Throw<InvalidPhoneNumberException>()
            .WithMessage("El número de teléfono no puede estar vacío.");
    }

    [Fact]
    public void Create_ShouldRemoveSpacesAndHyphens()
    {
        // Arrange
        var phoneWithSpaces = "+1 234 567 890";
        var phoneWithHyphens = "+1-234-567-890";

        // Act
        var phone1 = PhoneNumber.Create(phoneWithSpaces);
        var phone2 = PhoneNumber.Create(phoneWithHyphens);

        // Assert
        phone1.Value.Should().Be("+1234567890");
        phone2.Value.Should().Be("+1234567890");
    }

    [Fact]
    public void Create_ShouldTrimWhitespace()
    {
        // Arrange
        var phoneWithWhitespace = "  +1234567890  ";

        // Act
        var phoneNumber = PhoneNumber.Create(phoneWithWhitespace);

        // Assert
        phoneNumber.Value.Should().Be("+1234567890");
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var phone1 = PhoneNumber.Create("+1234567890");
        var phone2 = PhoneNumber.Create("+1234567890");

        // Act & Assert
        phone1.Should().Be(phone2);
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var phone1 = PhoneNumber.Create("+1234567890");
        var phone2 = PhoneNumber.Create("+9876543210");

        // Act & Assert
        phone1.Should().NotBe(phone2);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var phoneNumber = PhoneNumber.Create("+1234567890");

        // Act
        var result = phoneNumber.ToString();

        // Assert
        result.Should().Be("+1234567890");
    }

    [Fact]
    public void ImplicitConversion_ToString_ShouldWork()
    {
        // Arrange
        var phoneNumber = PhoneNumber.Create("+1234567890");

        // Act
        string phoneString = phoneNumber;

        // Assert
        phoneString.Should().Be("+1234567890");
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var phone1 = PhoneNumber.Create("+1234567890");
        var phone2 = PhoneNumber.Create("+1234567890");

        // Act & Assert
        phone1.GetHashCode().Should().Be(phone2.GetHashCode());
    }
}