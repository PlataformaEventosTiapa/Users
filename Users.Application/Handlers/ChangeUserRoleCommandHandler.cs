using MediatR;
using Users.Application.Commands;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand>
{
    private readonly IUserRepository _userRepository;
    // TODO: Inyectar IKeycloakService cuando lo implementes

    public ChangeUserRoleCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(
        ChangeUserRoleCommand request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        // TODO: Llamar a Keycloak para cambiar el rol
        // await _keycloakService.AssignRoleAsync(user.KeycloakId, request.RoleName);

        throw new NotImplementedException("Integración con Keycloak pendiente");
    }
}