using Users.Domain.Entities;

namespace Users.Domain.Interfaces;

public interface IUserPreferencesRepository
{
    Task<UserPreferences?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(UserPreferences preferences, CancellationToken cancellationToken = default);
    Task UpdateAsync(UserPreferences preferences, CancellationToken cancellationToken = default);
}