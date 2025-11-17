using MediatR;
using Users.Application.DTOs;
using Users.Application.Mappers;
using Users.Application.Queries;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto?> Handle(
        GetUserByIdQuery request, 
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        return user != null ? UserMapper.ToDto(user) : null;
    }
}