using Users.Domain.Entities;
using Users.Application.DTOs; // ⬅️ AGREGAR ESTA LÍNEA

namespace Users.Application.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(User user)
    {
        return new UserDto(
            user.Id,
            user.KeycloakId,
            user.Username.Value,
            user.Email.Value,
            user.FirstName,
            user.LastName,
            user.PhoneNumber?.Value,
            user.ProfileImageUrl,
            user.Bio,
            user.Status.ToString(),
            user.CreatedAt,
            user.UpdatedAt,
            user.LastLoginAt
        );
    }

    public static UserListDto ToListDto(User user)
    {
        return new UserListDto(
            user.Id,
            user.Username.Value,
            user.Email.Value,
            user.FirstName,
            user.LastName,
            user.Status.ToString(),
            user.CreatedAt
        );
    }

    public static List<UserListDto> ToListDto(List<User> users)
    {
        return users.Select(ToListDto).ToList();
    }
}