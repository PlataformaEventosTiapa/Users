// Users.Domain/Interfaces/IKeycloakService.cs
namespace Users.Domain.Interfaces;

public interface IKeycloakService
{
    /// <summary>
    /// Asigna un rol a un usuario en Keycloak
    /// </summary>
    Task AssignRoleAsync(string keycloakUserId, string roleName, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Remueve un rol de un usuario en Keycloak
    /// </summary>
    Task RemoveRoleAsync(string keycloakUserId, string roleName, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene los roles actuales de un usuario en Keycloak
    /// </summary>
    Task<List<string>> GetUserRolesAsync(string keycloakUserId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Habilita un usuario en Keycloak
    /// </summary>
    Task EnableUserAsync(string keycloakUserId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Deshabilita un usuario en Keycloak
    /// </summary>
    Task DisableUserAsync(string keycloakUserId, CancellationToken cancellationToken = default);
}