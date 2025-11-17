using MediatR;

namespace Users.Application.Commands;

public record DeactivateUserCommand(Guid UserId) : IRequest;