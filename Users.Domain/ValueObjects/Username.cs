using System.Text.RegularExpressions;
using Users.Domain.Common;
using Users.Domain.Exceptions;

namespace Users.Domain.ValueObjects;

public sealed class Username : ValueObject
{
    private const int MinLength = 3;
    private const int MaxLength = 50;
    private static readonly Regex UsernameRegex = new(
        @"^[a-zA-Z0-9_-]+$",
        RegexOptions.Compiled
    );

    public string Value { get; }

    private Username(string value)
    {
        Value = value;
    }

    public static Username Create(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new InvalidUsernameException("El nombre de usuario no puede estar vacío.");

        username = username.Trim();

        if (username.Length < MinLength)
            throw new InvalidUsernameException($"El nombre de usuario debe tener al menos {MinLength} caracteres.");

        if (username.Length > MaxLength)
            throw new InvalidUsernameException($"El nombre de usuario no puede exceder {MaxLength} caracteres.");

        if (!UsernameRegex.IsMatch(username))
            throw new InvalidUsernameException("El nombre de usuario solo puede contener letras, números, guiones y guiones bajos.");

        return new Username(username);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Username username) => username.Value;
}