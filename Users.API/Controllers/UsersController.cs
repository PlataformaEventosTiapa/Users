using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Users.Application.Commands;
using Users.Application.DTOs;
using Users.Application.Queries;

namespace Users.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IMediator mediator, ILogger<UsersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtener todos los usuarios (Admin)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserListDto>>> GetAllUsers()
    {
        var users = await _mediator.Send(new GetAllUsersQuery());
        return Ok(users);
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserById(Guid id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        return Ok(user);
    }

    /// <summary>
    /// Obtener perfil del usuario actual
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(keycloakId))
            return Unauthorized();

        var user = await _mediator.Send(new GetCurrentUserQuery(keycloakId));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        return Ok(user);
    }

    /// <summary>
    /// Actualizar perfil del usuario
    /// </summary>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UserDto>> UpdateUserProfile(
        Guid id, 
        [FromBody] UpdateUserProfileDto dto)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var isAdmin = User.IsInRole("Administrador");
        
        // Solo el propio usuario o un admin puede actualizar
        var targetUser = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (targetUser == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        if (targetUser.KeycloakId != keycloakId && !isAdmin)
            return Forbid();

        var command = new UpdateUserProfileCommand(
            id,
            dto.FirstName,
            dto.LastName,
            dto.PhoneNumber,
            dto.Bio
        );

        var updatedUser = await _mediator.Send(command);
        return Ok(updatedUser);
    }

    /// <summary>
    /// Cambiar roles de un usuario (Solo Admin)
    /// </summary>
    [HttpPut("{id}/roles")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> ChangeUserRole(
        Guid id,
        [FromBody] ChangeUserRoleRequest request)
    {
        var command = new ChangeUserRoleCommand(id, request.RoleName);
        await _mediator.Send(command);
        
        return Ok(new { message = "Rol actualizado exitosamente" });
    }

    /// <summary>
    /// Desactivar usuario (Solo Admin)
    /// </summary>
    [HttpPost("{id}/deactivate")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> DeactivateUser(Guid id)
    {
        var command = new DeactivateUserCommand(id);
        await _mediator.Send(command);
        
        return Ok(new { message = "Usuario desactivado exitosamente" });
    }

    /// <summary>
    /// Activar usuario (Solo Admin)
    /// </summary>
    [HttpPost("{id}/activate")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> ActivateUser(Guid id)
    {
        var command = new ActivateUserCommand(id);
        await _mediator.Send(command);
        
        return Ok(new { message = "Usuario activado exitosamente" });
    }

    
    //  ENDPOINTS DE PREFERENCIAS
   
    
    /// <summary>
    /// Obtener preferencias del usuario
    /// </summary>
    [HttpGet("{id}/preferences")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetUserPreferences(Guid id)
    {
        var query = new GetUserPreferencesQuery(id);
        var preferences = await _mediator.Send(query);
        
        if (preferences == null)
        {
            // Si no existen preferencias, crear las por defecto
            var command = new UpdateUserPreferencesCommand(
                id, null, null, null, null, null, null);
            await _mediator.Send(command);
            
            preferences = await _mediator.Send(query);
        }
        
        return Ok(preferences);
    }

    /// <summary>
    /// Actualizar preferencias del usuario
    /// </summary>
    [HttpPut("{id}/preferences")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> UpdateUserPreferences(
        Guid id,
        [FromBody] UpdatePreferencesDto dto)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var userQuery = new GetUserByIdQuery(id);
        var user = await _mediator.Send(userQuery);
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        // Solo el propio usuario o un admin puede actualizar
        if (user.KeycloakId != keycloakId && !User.IsInRole("Administrador"))
            return Forbid();

        var command = new UpdateUserPreferencesCommand(
            id,
            dto.FavoriteCategories,
            dto.Interests,
            dto.EmailNotifications,
            dto.SmsNotifications,
            dto.PushNotifications,
            dto.PreferredLanguage
        );

        await _mediator.Send(command);
        return Ok(new { message = "Preferencias actualizadas exitosamente" });
    }

    
    //  ENDPOINTS DE HISTORIAL DE ACTIVIDAD
    
    
    /// <summary>
    /// Obtener historial de actividad del usuario
    /// </summary>
    [HttpGet("{id}/history")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserActivityDto>>> GetUserHistory(
        Guid id,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var isAdmin = User.IsInRole("Administrador");
        
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        // Solo el propio usuario o un admin pueden ver el historial
        if (user.KeycloakId != keycloakId && !isAdmin)
            return Forbid();

        var query = new GetUserHistoryQuery(id, pageNumber, pageSize);
        var history = await _mediator.Send(query);
        
        return Ok(history);
    }

    /// <summary>
    /// Registrar actividad del usuario (uso interno o admin)
    /// </summary>
    [HttpPost("{id}/history")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult> RegisterUserActivity(
        Guid id,
        [FromBody] RegisterActivityDto dto)
    {
        var command = new RegisterUserActivityCommand(
            id,
            dto.ActivityType,
            dto.Description,
            dto.IpAddress,
            dto.UserAgent
        );

        var activityId = await _mediator.Send(command);
        
        return CreatedAtAction(
            nameof(GetUserHistory), 
            new { id }, 
            new { activityId });
    }

    
    //  ENDPOINTS PARA DIRECCIONES
 
    
    /// <summary>
    /// Obtener direcciones del usuario
    /// </summary>
    [HttpGet("{id}/addresses")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserAddressDto>>> GetUserAddresses(Guid id)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var isAdmin = User.IsInRole("Administrador");
        
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        // Solo el propio usuario o un admin pueden ver las direcciones
        if (user.KeycloakId != keycloakId && !isAdmin)
            return Forbid();

        var query = new GetUserAddressesQuery(id);
        var addresses = await _mediator.Send(query);
        
        return Ok(addresses);
    }

    /// <summary>
    /// Agregar dirección al usuario
    /// </summary>
    [HttpPost("{id}/addresses")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UserAddressDto>> AddUserAddress(
        Guid id,
        [FromBody] CreateAddressDto dto)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var isAdmin = User.IsInRole("Administrador");
        
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        // Solo el propio usuario o un admin pueden agregar direcciones
        if (user.KeycloakId != keycloakId && !isAdmin)
            return Forbid();

        var command = new AddUserAddressCommand(
            id,
            dto.Street,
            dto.City,
            dto.State,
            dto.PostalCode,
            dto.Country,
            dto.IsDefault
        );

        var address = await _mediator.Send(command);
        
        return CreatedAtAction(
            nameof(GetUserAddresses), 
            new { id }, 
            address);
    }

    /// <summary>
    /// Eliminar dirección del usuario
    /// </summary>
    [HttpDelete("{id}/addresses/{addressId}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> RemoveUserAddress(
        Guid id,
        Guid addressId)
    {
        var keycloakId = User.FindFirst("sub")?.Value;
        var isAdmin = User.IsInRole("Administrador");
        
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        
        if (user == null)
            return NotFound(new { message = "Usuario no encontrado" });
        
        // Solo el propio usuario o un admin pueden eliminar direcciones
        if (user.KeycloakId != keycloakId && !isAdmin)
            return Forbid();

        var command = new RemoveUserAddressCommand(id, addressId);
        await _mediator.Send(command);
        
        return Ok(new { message = "Dirección eliminada exitosamente" });
    }

    /// <summary>
    /// Sincronizar usuario con Keycloak (Solo Admin)
    /// </summary>
    [HttpPost("{id}/sync")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> SyncUser(Guid id)
    {
        // TODO: Implementar sincronización con Keycloak
        return Ok(new { message = "Sincronización iniciada" });
    }
}


//  RECORDS Y DTOs


public record ChangeUserRoleRequest(string RoleName);

public record UpdatePreferencesDto(
    List<string>? FavoriteCategories,
    List<string>? Interests,
    bool? EmailNotifications,
    bool? SmsNotifications,
    bool? PushNotifications,
    string? PreferredLanguage
);

public record RegisterActivityDto(
    string ActivityType,
    string Description,
    string? IpAddress,
    string? UserAgent
);