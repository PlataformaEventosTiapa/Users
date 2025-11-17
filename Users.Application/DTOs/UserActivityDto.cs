namespace Users.Application.DTOs;

public record UserActivityDto(
    Guid Id,
    Guid UserId,
    string ActivityType,
    string Description,
    string? IpAddress,
    string? UserAgent,
    DateTime OccurredAt
);