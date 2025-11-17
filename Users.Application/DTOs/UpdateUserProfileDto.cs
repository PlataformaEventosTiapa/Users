namespace Users.Application.DTOs;

public record UpdateUserProfileDto(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Bio
);