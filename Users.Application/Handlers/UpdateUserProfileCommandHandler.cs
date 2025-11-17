using MediatR;
using Users.Application.Commands;
using Users.Application.DTOs;
using Users.Application.Mappers;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class UpdateUserProfileCommandHandler 
    : IRequestHandler<UpdateUserProfileCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IEventBus _eventBus;

    public UpdateUserProfileCommandHandler(
        IUserRepository userRepository,
        IEventBus eventBus)
    {
        _userRepository = userRepository;
        _eventBus = eventBus;
    }

    public async Task<UserDto> Handle(
        UpdateUserProfileCommand request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        // Actualizar perfil
        user.UpdateProfile(
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.Bio
        );

        await _userRepository.UpdateAsync(user, cancellationToken);

        // Publicar evento
        await _eventBus.PublishAsync(new UserProfileUpdatedEvent
        {
            UserId = user.Id,
            Username = user.Username.Value,
            Email = user.Email.Value,
            FirstName = user.FirstName,
            LastName = user.LastName
        }, cancellationToken);

        return UserMapper.ToDto(user);
    }
}