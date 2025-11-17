using MediatR;
using Users.Application.DTOs;

namespace Users.Application.Queries;

public record GetAllUsersQuery() : IRequest<List<UserListDto>>;

