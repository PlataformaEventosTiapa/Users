using MediatR;
using Users.Application.Commands;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class RegisterUserActivityCommandHandler 
    : IRequestHandler<RegisterUserActivityCommand, Guid>
{
    private readonly IUserActivityRepository _activityRepository;
    private readonly IUserRepository _userRepository;

    public RegisterUserActivityCommandHandler(
        IUserActivityRepository activityRepository,
        IUserRepository userRepository)
    {
        _activityRepository = activityRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(
        RegisterUserActivityCommand request, 
        CancellationToken cancellationToken)
    {
        // Verificar que el usuario existe
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new Exception($"Usuario con ID {request.UserId} no encontrado");

        // Crear la actividad
        var activity = UserActivity.Create(
            request.UserId,
            request.ActivityType,
            request.Description,
            request.IpAddress,
            request.UserAgent
        );

        // Guardar
        await _activityRepository.AddAsync(activity, cancellationToken);

        return activity.Id;
    }
}