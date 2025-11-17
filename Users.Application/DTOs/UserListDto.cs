namespace Users.Application.DTOs;

public record UserListDto(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string Status,
    DateTime CreatedAt
);