using Users.Domain.Common;

namespace Users.Domain.Events;

public class UserDeactivatedEvent : DomainEvent
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime DeactivatedAt { get; set; }
}