// Users.Infrastructure/Keycloak/KeycloakService.cs
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Users.Domain.Interfaces;

namespace Users.Infrastructure.Keycloak;

public class KeycloakService : IKeycloakService
{
    private readonly HttpClient _httpClient;
    private readonly KeycloakSettings _settings;

    public KeycloakService(HttpClient httpClient, IOptions<KeycloakSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task AssignRoleAsync(string keycloakUserId, string roleName, CancellationToken cancellationToken = default)
    {
        var adminToken = await GetAdminTokenAsync(cancellationToken);
        
        // 1 Obtener el rol de Keycloak por nombre
        var role = await GetRoleByNameAsync(roleName, adminToken, cancellationToken);
        
        if (role == null)
            throw new Exception($"Rol '{roleName}' no encontrado en Keycloak");

        // 2 Asignar el rol al usuario
        var assignRoleEndpoint = $"http://localhost:8080/admin/realms/{_settings.Realm}/users/{keycloakUserId}/role-mappings/realm";
        
        var request = new HttpRequestMessage(HttpMethod.Post, assignRoleEndpoint)
        {
            Content = JsonContent.Create(new[] { new { id = role.Id, name = role.Name } })
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"Error asignando rol: {response.StatusCode} - {errorContent}");
        }
    }

    public async Task RemoveRoleAsync(string keycloakUserId, string roleName, CancellationToken cancellationToken = default)
    {
        var adminToken = await GetAdminTokenAsync(cancellationToken);
        
        var role = await GetRoleByNameAsync(roleName, adminToken, cancellationToken);
        
        if (role == null)
            throw new Exception($"Rol '{roleName}' no encontrado en Keycloak");

        var removeRoleEndpoint = $"http://localhost:8080/admin/realms/{_settings.Realm}/users/{keycloakUserId}/role-mappings/realm";
        
        var request = new HttpRequestMessage(HttpMethod.Delete, removeRoleEndpoint)
        {
            Content = JsonContent.Create(new[] { new { id = role.Id, name = role.Name } })
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"Error removiendo rol: {response.StatusCode} - {errorContent}");
        }
    }

    public async Task<List<string>> GetUserRolesAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        var adminToken = await GetAdminTokenAsync(cancellationToken);
        
        var rolesEndpoint = $"http://localhost:8080/admin/realms/{_settings.Realm}/users/{keycloakUserId}/role-mappings/realm";
        
        var request = new HttpRequestMessage(HttpMethod.Get, rolesEndpoint);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var roles = await response.Content.ReadFromJsonAsync<List<KeycloakRole>>(cancellationToken);
        
        return roles?.Select(r => r.Name).ToList() ?? new List<string>();
    }

    public async Task EnableUserAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        await UpdateUserEnabledStatusAsync(keycloakUserId, true, cancellationToken);
    }

    public async Task DisableUserAsync(string keycloakUserId, CancellationToken cancellationToken = default)
    {
        await UpdateUserEnabledStatusAsync(keycloakUserId, false, cancellationToken);
    }

    //  MÉTODOS PRIVADOS AUXILIARES

    private async Task<KeycloakRole?> GetRoleByNameAsync(string roleName, string adminToken, CancellationToken cancellationToken)
    {
        var rolesEndpoint = $"http://localhost:8080/admin/realms/{_settings.Realm}/roles";
        
        var request = new HttpRequestMessage(HttpMethod.Get, rolesEndpoint);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var roles = await response.Content.ReadFromJsonAsync<List<KeycloakRole>>(cancellationToken);
        
        return roles?.FirstOrDefault(r => r.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase));
    }

    private async Task UpdateUserEnabledStatusAsync(string keycloakUserId, bool enabled, CancellationToken cancellationToken)
    {
        var adminToken = await GetAdminTokenAsync(cancellationToken);
        
        var updateUserEndpoint = $"http://localhost:8080/admin/realms/{_settings.Realm}/users/{keycloakUserId}";
        
        var request = new HttpRequestMessage(HttpMethod.Put, updateUserEndpoint)
        {
            Content = JsonContent.Create(new { enabled })
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"Error actualizando estado del usuario: {response.StatusCode} - {errorContent}");
        }
    }

    private async Task<string> GetAdminTokenAsync(CancellationToken cancellationToken)
    {
        var tokenEndpoint = $"http://localhost:8080/realms/master/protocol/openid-connect/token";

        var requestData = new Dictionary<string, string>
        {
            { "client_id", "admin-cli" },
            { "grant_type", "password" },
            { "username", _settings.AdminUsername },
            { "password", _settings.AdminPassword }
        };

        var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(requestData), cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new Exception($"Error obteniendo token admin: {response.StatusCode} - {errorContent}");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken);
        return tokenResponse!.AccessToken;
    }
}

//  CLASES AUXILIARES

internal class KeycloakRole
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

internal class TokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    
    [System.Text.Json.Serialization.JsonPropertyName("access_token")]
    public string Access_Token
    {
        get => AccessToken;
        set => AccessToken = value;
    }
}

public class KeycloakSettings
{
    public string Authority { get; set; } = string.Empty;
    public string Realm { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string AdminUsername { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
}