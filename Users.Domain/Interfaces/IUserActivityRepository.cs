using Users.Domain.Entities;

namespace Users.Domain.Interfaces;

public interface IUserActivityRepository
{
    Task<UserActivity> AddAsync(UserActivity activity, CancellationToken cancellationToken = default);
    Task<List<UserActivity>> GetByUserIdAsync(
        Guid userId, 
        int pageNumber, 
        int pageSize, 
        CancellationToken cancellationToken = default);
    Task<int> GetCountByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}