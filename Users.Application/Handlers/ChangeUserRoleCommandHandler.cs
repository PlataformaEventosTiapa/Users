// Users.Application/Handlers/ChangeUserRoleCommandHandler.cs
using MediatR;
using Users.Application.Commands;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IKeycloakService _keycloakService;

    public ChangeUserRoleCommandHandler(
        IUserRepository userRepository,
        IKeycloakService keycloakService)
    {
        _userRepository = userRepository;
        _keycloakService = keycloakService;
    }

    public async Task Handle(
        ChangeUserRoleCommand request, 
        CancellationToken cancellationToken)
    {
        // 1 Verificar que el usuario existe
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        // 2 Obtener roles actuales del usuario en Keycloak
        var currentRoles = await _keycloakService.GetUserRolesAsync(user.KeycloakId, cancellationToken);

        // 3 Remover roles anteriores (excepto los del sistema como 'offline_access', etc.)
        var systemRoles = new[] { "offline_access", "default-roles-tu-realm", "uma_authorization" };
        var rolesToRemove = currentRoles.Where(r => !systemRoles.Contains(r)).ToList();

        foreach (var roleToRemove in rolesToRemove)
        {
            await _keycloakService.RemoveRoleAsync(user.KeycloakId, roleToRemove, cancellationToken);
        }

        // 4 Asignar el nuevo rol
        await _keycloakService.AssignRoleAsync(user.KeycloakId, request.RoleName, cancellationToken);

        // Nota: También podríamos agregar "Usuario" como rol base si es necesario
        if (request.RoleName != "Usuario" && !currentRoles.Contains("Usuario"))
        {
            await _keycloakService.AssignRoleAsync(user.KeycloakId, "Usuario", cancellationToken);
        }
    }
}