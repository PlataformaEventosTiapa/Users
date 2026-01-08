using Users.Domain.Common;

namespace Users.Domain.Events;

public class UsuarioPreferenciasUpdatedEvent : DomainEvent
{
    public Guid UserId { get; set; }
    public List<string> FavoriteCategories { get; set; } = new();
    public List<string> Interests { get; set; } = new();
    public DateTime UpdatedAt { get; set; }
}
