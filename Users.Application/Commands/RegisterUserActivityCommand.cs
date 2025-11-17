using MediatR;

namespace Users.Application.Commands;

public record RegisterUserActivityCommand(
    Guid UserId,
    string ActivityType,
    string Description,
    string? IpAddress = null,
    string? UserAgent = null
) : IRequest<Guid>;