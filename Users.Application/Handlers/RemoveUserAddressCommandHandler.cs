using MediatR;
using Users.Application.Commands;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class RemoveUserAddressCommandHandler 
    : IRequestHandler<RemoveUserAddressCommand>
{
    private readonly IUserAddressRepository _addressRepository;

    public RemoveUserAddressCommandHandler(IUserAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task Handle(
        RemoveUserAddressCommand request, 
        CancellationToken cancellationToken)
    {
        var address = await _addressRepository.GetByIdAsync(request.AddressId, cancellationToken);
        
        if (address == null)
            throw new Exception($"Dirección con ID {request.AddressId} no encontrada");

        if (address.UserId != request.UserId)
            throw new Exception("No tienes permiso para eliminar esta dirección");

        await _addressRepository.RemoveAsync(address, cancellationToken);
    }
}