using Users.Domain.Events;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Users.Application.Consumers;

/// <summary>
/// Consumer que escucha eventos de actualización de perfil y registra la actividad
/// </summary>
public class UserProfileUpdatedConsumer
{
    private readonly IUserActivityRepository _activityRepository;
    private readonly ILogger<UserProfileUpdatedConsumer> _logger;

    public UserProfileUpdatedConsumer(
        IUserActivityRepository activityRepository,
        ILogger<UserProfileUpdatedConsumer> logger)
    {
        _activityRepository = activityRepository;
        _logger = logger;
    }

    public async Task HandleAsync(UserProfileUpdatedEvent evento, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("📝 Registrando actividad de actualización de perfil para usuario {UserId}", evento.UserId);

            var activity = UserActivity.Create(
                userId: evento.UserId,
                activityType: "profile_update",
                description: $"Perfil actualizado: {evento.FirstName} {evento.LastName}",
                ipAddress: null, // No disponible en el evento
                userAgent: null  // No disponible en el evento
            );

            await _activityRepository.AddAsync(activity, cancellationToken);

            _logger.LogInformation("✅ Actividad registrada exitosamente para usuario {UserId}", evento.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error registrando actividad de perfil para usuario {UserId}", evento.UserId);
            // No re-lanzar la excepción para no afectar el flujo principal
        }
    }
}
