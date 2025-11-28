// Users.Application/Handlers/DeactivateUserCommandHandler.cs
using MediatR;
using Users.Application.Commands;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IKeycloakService _keycloakService; 
    private readonly IEventBus _eventBus;

    public DeactivateUserCommandHandler(
        IUserRepository userRepository,
        IKeycloakService keycloakService,
        IEventBus eventBus)
    {
        _userRepository = userRepository;
        _keycloakService = keycloakService;
        _eventBus = eventBus;
    }

    public async Task Handle(
        DeactivateUserCommand request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        // 1 Desactivar en la base de datos
        user.Deactivate();
        await _userRepository.UpdateAsync(user, cancellationToken);

        // 2 Desactivar en Keycloak (esto invalida las sesiones)
        await _keycloakService.DisableUserAsync(user.KeycloakId, cancellationToken);

        // 3 Publicar evento
        await _eventBus.PublishAsync(new UserDeactivatedEvent
        {
            UserId = user.Id,
            Username = user.Username.Value,
            DeactivatedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}