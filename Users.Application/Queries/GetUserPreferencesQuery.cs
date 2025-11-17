using MediatR;
using Users.Domain.Entities;

namespace Users.Application.Queries;

public record GetUserPreferencesQuery(Guid UserId) : IRequest<UserPreferences?>;