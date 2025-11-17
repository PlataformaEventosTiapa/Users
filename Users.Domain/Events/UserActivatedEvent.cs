using Users.Domain.Common;

namespace Users.Domain.Events;

public class UserActivatedEvent : DomainEvent
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime ActivatedAt { get; set; }
}