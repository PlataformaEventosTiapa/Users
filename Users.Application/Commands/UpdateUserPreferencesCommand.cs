using MediatR;

namespace Users.Application.Commands;

public record UpdateUserPreferencesCommand(
    Guid UserId,
    List<string>? FavoriteCategories,
    List<string>? Interests,
    bool? EmailNotifications,
    bool? SmsNotifications,
    bool? PushNotifications,
    string? PreferredLanguage
) : IRequest;