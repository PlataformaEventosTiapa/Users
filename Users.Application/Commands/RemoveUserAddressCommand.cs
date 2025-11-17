using MediatR;

namespace Users.Application.Commands;

public record RemoveUserAddressCommand(
    Guid UserId,
    Guid AddressId
) : IRequest;