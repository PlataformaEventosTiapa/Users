using Users.Domain.Common;

namespace Users.Domain.Entities;

public class UserPreferences : Entity<Guid>
{
    public Guid UserId { get; private set; }
    public List<string> FavoriteCategories { get; private set; } = new();
    public List<string> Interests { get; private set; } = new();
    public bool EmailNotifications { get; private set; }
    public bool SmsNotifications { get; private set; }
    public bool PushNotifications { get; private set; }
    public string? PreferredLanguage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;

    private UserPreferences() { }

    private UserPreferences(Guid userId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        EmailNotifications = true;
        PushNotifications = true;
        SmsNotifications = false;
        PreferredLanguage = "es";
        CreatedAt = DateTime.UtcNow;
    }

    public static UserPreferences CreateDefault(Guid userId)
    {
        return new UserPreferences(userId);
    }

    public void UpdateCategories(List<string> categories)
    {
        FavoriteCategories = categories ?? new List<string>();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateInterests(List<string> interests)
    {
        Interests = interests ?? new List<string>();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateNotificationSettings(
        bool email, 
        bool sms, 
        bool push)
    {
        EmailNotifications = email;
        SmsNotifications = sms;
        PushNotifications = push;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLanguage(string language)
    {
        PreferredLanguage = language;
        UpdatedAt = DateTime.UtcNow;
    }
}