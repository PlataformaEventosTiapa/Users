using MediatR;
using Users.Application.Commands;
using Users.Domain.Events;
using Users.Domain.Exceptions;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class ActivateUserCommandHandler : IRequestHandler<ActivateUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IEventBus _eventBus;

    public ActivateUserCommandHandler(
        IUserRepository userRepository,
        IEventBus eventBus)
    {
        _userRepository = userRepository;
        _eventBus = eventBus;
    }

    public async Task Handle(
        ActivateUserCommand request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new UserNotFoundException($"Usuario con ID {request.UserId} no encontrado");

        user.Activate();
        await _userRepository.UpdateAsync(user, cancellationToken);

        await _eventBus.PublishAsync(new UserActivatedEvent
        {
            UserId = user.Id,
            Username = user.Username.Value,
            ActivatedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}