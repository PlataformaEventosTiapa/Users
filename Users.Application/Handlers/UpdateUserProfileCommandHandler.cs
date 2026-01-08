using MediatR;
using Users.Application.Commands;
using Users.Application.Consumers;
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
    private readonly UserProfileUpdatedConsumer _activityConsumer;

    public UpdateUserProfileCommandHandler(
        IUserRepository userRepository,
        IEventBus eventBus,
        UserProfileUpdatedConsumer activityConsumer)
    {
        _userRepository = userRepository;
        _eventBus = eventBus;
        _activityConsumer = activityConsumer;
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
        var profileUpdatedEvent = new UserProfileUpdatedEvent
        {
            UserId = user.Id,
            Username = user.Username.Value,
            Email = user.Email.Value,
            FirstName = user.FirstName,
            LastName = user.LastName
        };

        await _eventBus.PublishAsync(profileUpdatedEvent, cancellationToken);

        // Registrar actividad
        await _activityConsumer.HandleAsync(profileUpdatedEvent, cancellationToken);

        return UserMapper.ToDto(user);
    }
}