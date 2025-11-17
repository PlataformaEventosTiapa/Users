namespace Users.Application.DTOs;

public record UserDto(
    Guid Id,
    string KeycloakId,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? ProfileImageUrl,
    string? Bio,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? LastLoginAt
);