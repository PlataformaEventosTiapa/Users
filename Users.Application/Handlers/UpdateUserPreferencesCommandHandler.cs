using MediatR;
using Users.Application.Commands;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class UpdateUserPreferencesCommandHandler 
    : IRequestHandler<UpdateUserPreferencesCommand>
{
    private readonly IUserPreferencesRepository _repository;

    public UpdateUserPreferencesCommandHandler(IUserPreferencesRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        UpdateUserPreferencesCommand request, 
        CancellationToken cancellationToken)
    {
        var preferences = await _repository.GetByUserIdAsync(
            request.UserId, 
            cancellationToken);

        if (preferences == null)
        {
            preferences = UserPreferences.CreateDefault(request.UserId);
            await _repository.AddAsync(preferences, cancellationToken);
            
            // Volver a obtener para actualizar
            preferences = await _repository.GetByUserIdAsync(
                request.UserId, 
                cancellationToken);
        }

        if (request.FavoriteCategories != null)
            preferences!.UpdateCategories(request.FavoriteCategories);

        if (request.Interests != null)
            preferences!.UpdateInterests(request.Interests);

        if (request.EmailNotifications.HasValue || 
            request.SmsNotifications.HasValue || 
            request.PushNotifications.HasValue)
        {
            preferences!.UpdateNotificationSettings(
                request.EmailNotifications ?? preferences.EmailNotifications,
                request.SmsNotifications ?? preferences.SmsNotifications,
                request.PushNotifications ?? preferences.PushNotifications
            );
        }

        if (request.PreferredLanguage != null)
            preferences!.UpdateLanguage(request.PreferredLanguage);

        await _repository.UpdateAsync(preferences!, cancellationToken);
    }
}