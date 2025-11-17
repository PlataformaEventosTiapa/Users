using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Queries;

public record GetCurrentUserQuery(string KeycloakId) : IRequest<UserDto?>;