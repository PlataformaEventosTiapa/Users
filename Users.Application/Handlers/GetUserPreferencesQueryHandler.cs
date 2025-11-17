using MediatR;
using Users.Application.Queries;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Application.Handlers;

public class GetUserPreferencesQueryHandler 
    : IRequestHandler<GetUserPreferencesQuery, UserPreferences?>
{
    private readonly IUserPreferencesRepository _repository;

    public GetUserPreferencesQueryHandler(IUserPreferencesRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserPreferences?> Handle(
        GetUserPreferencesQuery request, 
        CancellationToken cancellationToken)
    {
        return await _repository.GetByUserIdAsync(request.UserId, cancellationToken);
    }
}