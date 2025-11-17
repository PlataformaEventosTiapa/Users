using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Commands;

public record UpdateUserProfileCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Bio
) : IRequest<UserDto>;