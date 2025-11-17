using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Infrastructure.Persistence.PostgreSQL.Repositories;

public class UserPreferencesRepository : IUserPreferencesRepository
{
    private readonly UsersDbContext _context;

    public UserPreferencesRepository(UsersDbContext context)
    {
        _context = context;
    }

    public async Task<UserPreferences?> GetByUserIdAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(
        UserPreferences preferences, 
        CancellationToken cancellationToken = default)
    {
        await _context.UserPreferences.AddAsync(preferences, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        UserPreferences preferences, 
        CancellationToken cancellationToken = default)
    {
        _context.UserPreferences.Update(preferences);
        await _context.SaveChangesAsync(cancellationToken);
    }
}