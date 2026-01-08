using MediatR;
using Users.Application.Commands;
using Users.Application.DTOs;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class AddUserAddressCommandHandler 
    : IRequestHandler<AddUserAddressCommand, UserAddressDto>
{
    private readonly IUserAddressRepository _addressRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserActivityRepository _activityRepository;

    public AddUserAddressCommandHandler(
        IUserAddressRepository addressRepository,
        IUserRepository userRepository,
        IUserActivityRepository activityRepository)
    {
        _addressRepository = addressRepository;
        _userRepository = userRepository;
        _activityRepository = activityRepository;
    }

    public async Task<UserAddressDto> Handle(
        AddUserAddressCommand request, 
        CancellationToken cancellationToken)
    {
        // Verificar que el usuario existe
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
            throw new Exception($"Usuario con ID {request.UserId} no encontrado");

        // Si la nueva dirección es default, quitar default de las demás
        if (request.IsDefault)
        {
            await _addressRepository.RemoveDefaultFromAllAsync(request.UserId, cancellationToken);
        }

        // Crear la dirección
        var address = UserAddress.Create(
            request.UserId,
            request.Street,
            request.City,
            request.State,
            request.PostalCode,
            request.Country,
            request.IsDefault
        );

        // Guardar
        await _addressRepository.AddAsync(address, cancellationToken);

        // Registrar actividad
        var activity = UserActivity.Create(
            userId: request.UserId,
            activityType: "address_added",
            description: $"Nueva dirección agregada: {address.City}, {address.Country}",
            ipAddress: null,
            userAgent: null
        );
        await _activityRepository.AddAsync(activity, cancellationToken);

        return new UserAddressDto(
            address.Id,
            address.UserId,
            address.Street,
            address.City,
            address.State,
            address.PostalCode,
            address.Country,
            address.IsDefault,
            address.CreatedAt
        );
    }
}