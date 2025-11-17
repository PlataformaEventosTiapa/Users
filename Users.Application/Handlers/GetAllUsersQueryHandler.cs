using MediatR;
using Users.Application.DTOs;
using Users.Application.Mappers;
using Users.Application.Queries;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserListDto>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserListDto>> Handle(
        GetAllUsersQuery request, 
        CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return UserMapper.ToListDto(users);
    }
}