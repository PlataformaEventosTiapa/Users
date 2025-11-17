using MediatR;
using Users.Application.DTOs;
using Users.Application.Mappers;
using Users.Application.Queries;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto?>
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> Handle(
        GetCurrentUserQuery request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByKeycloakIdAsync(
            request.KeycloakId, 
            cancellationToken);
        
        return user != null ? UserMapper.ToDto(user) : null;
    }
}