using MediatR;
using Users.Application.DTOs;
using Users.Application.Queries;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetUserAddressesQueryHandler 
    : IRequestHandler<GetUserAddressesQuery, List<UserAddressDto>>
{
    private readonly IUserAddressRepository _addressRepository;

    public GetUserAddressesQueryHandler(IUserAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public async Task<List<UserAddressDto>> Handle(
        GetUserAddressesQuery request, 
        CancellationToken cancellationToken)
    {
        var addresses = await _addressRepository.GetByUserIdAsync(
            request.UserId, 
            cancellationToken);

        return addresses.Select(a => new UserAddressDto(
            a.Id,
            a.UserId,
            a.Street,
            a.City,
            a.State,
            a.PostalCode,
            a.Country,
            a.IsDefault,
            a.CreatedAt
        )).ToList();
    }
}