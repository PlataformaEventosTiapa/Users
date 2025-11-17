using MediatR;

namespace Users.Application.Commands;

public record ActivateUserCommand(Guid UserId) : IRequest;
