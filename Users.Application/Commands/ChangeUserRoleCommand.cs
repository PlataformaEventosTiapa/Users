using MediatR;

namespace Users.Application.Commands;

public record ChangeUserRoleCommand(
    Guid UserId,
    string RoleName
) : IRequest;