using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Commands;

public record AddUserAddressCommand(
    Guid UserId,
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country,
    bool IsDefault
) : IRequest<UserAddressDto>;