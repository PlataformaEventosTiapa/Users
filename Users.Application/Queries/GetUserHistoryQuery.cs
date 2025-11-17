using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Queries;

public record GetUserHistoryQuery(
    Guid UserId,
    int PageNumber = 1,
    int PageSize = 50
) : IRequest<List<UserActivityDto>>;