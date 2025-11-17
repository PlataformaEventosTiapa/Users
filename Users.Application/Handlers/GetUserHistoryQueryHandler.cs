using MediatR;
using Users.Application.DTOs;
using Users.Application.Queries;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetUserHistoryQueryHandler 
    : IRequestHandler<GetUserHistoryQuery, List<UserActivityDto>>
{
    private readonly IUserActivityRepository _activityRepository;

    public GetUserHistoryQueryHandler(IUserActivityRepository activityRepository)
    {
        _activityRepository = activityRepository;
    }

    public async Task<List<UserActivityDto>> Handle(
        GetUserHistoryQuery request, 
        CancellationToken cancellationToken)
    {
        var activities = await _activityRepository.GetByUserIdAsync(
            request.UserId,
            request.PageNumber,
            request.PageSize,
            cancellationToken
        );

        return activities.Select(a => new UserActivityDto(
            a.Id,
            a.UserId,
            a.ActivityType,
            a.Description,
            a.IpAddress,
            a.UserAgent,
            a.OccurredAt
        )).ToList();
    }
}