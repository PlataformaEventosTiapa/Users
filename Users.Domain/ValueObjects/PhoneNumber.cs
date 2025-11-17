using System.Text.RegularExpressions;
using Users.Domain.Common;
using Users.Domain.Exceptions;

namespace Users.Domain.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
    private static readonly Regex PhoneRegex = new(
        @"^\+?[1-9]\d{1,14}$",
        RegexOptions.Compiled
    );

    public string Value { get; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static PhoneNumber Create(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new InvalidPhoneNumberException("El número de teléfono no puede estar vacío.");

        phoneNumber = phoneNumber.Trim().Replace(" ", "").Replace("-", "");

        if (!PhoneRegex.IsMatch(phoneNumber))
            throw new InvalidPhoneNumberException($"El número de teléfono '{phoneNumber}' no es válido.");

        return new PhoneNumber(phoneNumber);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(PhoneNumber phoneNumber) => phoneNumber.Value;
}