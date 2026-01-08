using MediatR;
using Users.Application.Commands;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Users.Domain.Events;

namespace Users.Application.Handlers;

public class UpdateUserPreferencesCommandHandler 
    : IRequestHandler<UpdateUserPreferencesCommand>
{
    private readonly IUserPreferencesRepository _repository;
    private readonly IUserActivityRepository _activityRepository;
    private readonly IEventBus _eventBus;

    public UpdateUserPreferencesCommandHandler(
        IUserPreferencesRepository repository,
        IUserActivityRepository activityRepository,
        IEventBus eventBus)
    {
        _repository = repository;
        _activityRepository = activityRepository;
        _eventBus = eventBus;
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

        // Registrar actividad
        var activity = UserActivity.Create(
            userId: request.UserId,
            activityType: "preferences_update",
            description: "Preferencias de usuario actualizadas",
            ipAddress: null,
            userAgent: null
        );
        await _activityRepository.AddAsync(activity, cancellationToken);

        // Publicar evento para que otros microservicios se enteren
        Console.WriteLine($"📤 [Users API] Preparando evento para usuario {request.UserId}");
        Console.WriteLine($"📤 [Users API] Categorías: {string.Join(", ", preferences!.FavoriteCategories)}");
        
        var preferenciasEvent = new UsuarioPreferenciasUpdatedEvent
        {
            UserId = request.UserId,
            FavoriteCategories = preferences!.FavoriteCategories,
            Interests = preferences.Interests,
            UpdatedAt = DateTime.UtcNow
        };
        
        Console.WriteLine($"📤 [Users API] Publicando evento a RabbitMQ...");
        await _eventBus.PublishAsync(preferenciasEvent, cancellationToken);
        Console.WriteLine($"✅ [Users API] Evento publicado exitosamente");
    }
}