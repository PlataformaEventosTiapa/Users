using Users.Domain.Common;

namespace Users.Domain.Entities;

public class UserActivity : Entity<Guid>
{
    public Guid UserId { get; private set; }
    public string ActivityType { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public DateTime OccurredAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private UserActivity() { }

    private UserActivity(
        Guid userId,
        string activityType,
        string description,
        string? ipAddress,
        string? userAgent)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        ActivityType = activityType;
        Description = description;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        OccurredAt = DateTime.UtcNow;
    }

    public static UserActivity Create(
        Guid userId,
        string activityType,
        string description,
        string? ipAddress = null,
        string? userAgent = null)
    {
        return new UserActivity(userId, activityType, description, ipAddress, userAgent);
    }
}