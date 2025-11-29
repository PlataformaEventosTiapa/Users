using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Users.Infrastructure.Persistence.PostgreSQL;

public class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
{
    public UsersDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<UsersDbContext>();
        
        optionsBuilder.UseNpgsql(
            "Host=postgres-users;Port=5432;Database=users_db;Username=postgres;Password=postgres123",
            b => b.MigrationsAssembly("Users.Infrastructure")
        );

        return new UsersDbContext(optionsBuilder.Options);
    }
}