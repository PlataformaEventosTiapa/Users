using MediatR;
using Users.Application.Commands;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IEventBus _eventBus;

    public DeactivateUserCommandHandler(
        IUserRepository userRepository,
        IEventBus eventBus)
    {
        _userRepository = userRepository;
        _eventBus = eventBus;
    }

    public async Task Handle(
        DeactivateUserCommand request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        user.Deactivate();
        await _userRepository.UpdateAsync(user, cancellationToken);

        await _eventBus.PublishAsync(new UserDeactivatedEvent
        {
            UserId = user.Id,
            Username = user.Username.Value,
            DeactivatedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}