using Users.Domain.Entities;

namespace Users.Domain.Interfaces;

public interface IUserAddressRepository
{
    Task<List<UserAddress>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserAddress?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserAddress> AddAsync(UserAddress address, CancellationToken cancellationToken = default);
    Task RemoveAsync(UserAddress address, CancellationToken cancellationToken = default);
    Task<UserAddress?> GetDefaultByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task RemoveDefaultFromAllAsync(Guid userId, CancellationToken cancellationToken = default);
}