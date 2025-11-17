using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Queries;

public record GetUserAddressesQuery(Guid UserId) : IRequest<List<UserAddressDto>>;