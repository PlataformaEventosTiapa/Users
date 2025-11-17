using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Infrastructure.Persistence.PostgreSQL.Repositories;

public class UserAddressRepository : IUserAddressRepository
{
    private readonly UsersDbContext _context;

    public UserAddressRepository(UsersDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserAddress>> GetByUserIdAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserAddresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserAddress?> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserAddresses.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<UserAddress> AddAsync(
        UserAddress address, 
        CancellationToken cancellationToken = default)
    {
        await _context.UserAddresses.AddAsync(address, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return address;
    }

    public async Task RemoveAsync(
        UserAddress address, 
        CancellationToken cancellationToken = default)
    {
        _context.UserAddresses.Remove(address);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserAddress?> GetDefaultByUserIdAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserAddresses
            .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault, cancellationToken);
    }

    public async Task RemoveDefaultFromAllAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        var addresses = await _context.UserAddresses
            .Where(a => a.UserId == userId && a.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var address in addresses)
        {
            address.RemoveDefault();
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}