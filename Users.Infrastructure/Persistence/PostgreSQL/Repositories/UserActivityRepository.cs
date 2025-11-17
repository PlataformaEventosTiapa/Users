using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Domain.Interfaces;

namespace Users.Infrastructure.Persistence.PostgreSQL.Repositories;

public class UserActivityRepository : IUserActivityRepository
{
    private readonly UsersDbContext _context;

    public UserActivityRepository(UsersDbContext context)
    {
        _context = context;
    }

    public async Task<UserActivity> AddAsync(
        UserActivity activity, 
        CancellationToken cancellationToken = default)
    {
        await _context.UserActivities.AddAsync(activity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return activity;
    }

    public async Task<List<UserActivity>> GetByUserIdAsync(
        Guid userId, 
        int pageNumber, 
        int pageSize, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserActivities
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.OccurredAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountByUserIdAsync(
        Guid userId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.UserActivities
            .CountAsync(a => a.UserId == userId, cancellationToken);
    }
}