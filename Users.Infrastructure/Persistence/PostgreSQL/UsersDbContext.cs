using Microsoft.EntityFrameworkCore;
using Users.Domain.Entities;
using Users.Domain.ValueObjects;

namespace Users.Infrastructure.Persistence.PostgreSQL;

public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserPreferences> UserPreferences { get; set; } = null!;
    public DbSet<UserActivity> UserActivities { get; set; } = null!;
    public DbSet<UserAddress> UserAddresses { get; set; } = null!; 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

       
        // CONFIGURACIÓN DE USER 
        
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("Id").IsRequired();
            entity.Property(e => e.KeycloakId).HasColumnName("KeycloakId").HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.KeycloakId).IsUnique().HasDatabaseName("IX_Users_KeycloakId");

            entity.Property(e => e.Username)
                .HasConversion(username => username.Value, value => Username.Create(value))
                .HasColumnName("Username").HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique().HasDatabaseName("IX_Users_Username");

            entity.Property(e => e.Email)
                .HasConversion(email => email.Value, value => Email.Create(value))
                .HasColumnName("Email").HasMaxLength(255).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Users_Email");

            entity.Property(e => e.FirstName).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasColumnName("LastName").HasMaxLength(100).IsRequired();

            entity.Property(e => e.PhoneNumber)
                .HasConversion(
                    phoneNumber => phoneNumber != null ? phoneNumber.Value : null,
                    value => value != null ? PhoneNumber.Create(value) : null)
                .HasColumnName("PhoneNumber").HasMaxLength(20);

            entity.Property(e => e.ProfileImageUrl).HasColumnName("ProfileImageUrl").HasMaxLength(500);
            entity.Property(e => e.Bio).HasColumnName("Bio").HasMaxLength(500);
            entity.Property(e => e.Status).HasColumnName("Status").HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
            entity.Property(e => e.LastLoginAt).HasColumnName("LastLoginAt");
        });

        
        //  CONFIGURACIÓN DE USERPREFERENCES
     
        modelBuilder.Entity<UserPreferences>(entity =>
        {
            entity.ToTable("UserPreferences");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.UserId).IsRequired();
            
            entity.Property(p => p.FavoriteCategories)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .HasMaxLength(500);

            entity.Property(p => p.Interests)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .HasMaxLength(500);

            entity.Property(p => p.EmailNotifications).IsRequired();
            entity.Property(p => p.SmsNotifications).IsRequired();
            entity.Property(p => p.PushNotifications).IsRequired();
            entity.Property(p => p.PreferredLanguage).HasMaxLength(10);
            entity.Property(p => p.CreatedAt).IsRequired();
            entity.Property(p => p.UpdatedAt);

            entity.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<UserPreferences>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        
        //  CONFIGURACIÓN DE USERACTIVITY
        
        modelBuilder.Entity<UserActivity>(entity =>
        {
            entity.ToTable("UserActivities");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.UserId).IsRequired();
            entity.Property(a => a.ActivityType).HasMaxLength(50).IsRequired();
            entity.Property(a => a.Description).HasMaxLength(500).IsRequired();
            entity.Property(a => a.IpAddress).HasMaxLength(50);
            entity.Property(a => a.UserAgent).HasMaxLength(500);
            entity.Property(a => a.OccurredAt).IsRequired();

            entity.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(a => a.UserId);
            entity.HasIndex(a => a.OccurredAt);
        });

       
        //  CONFIGURACIÓN DE USERADDRESS 
      
        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.ToTable("UserAddresses");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.UserId).IsRequired();
            entity.Property(a => a.Street).HasMaxLength(200).IsRequired();
            entity.Property(a => a.City).HasMaxLength(100).IsRequired();
            entity.Property(a => a.State).HasMaxLength(100).IsRequired();
            entity.Property(a => a.PostalCode).HasMaxLength(20).IsRequired();
            entity.Property(a => a.Country).HasMaxLength(100).IsRequired();
            entity.Property(a => a.IsDefault).IsRequired();
            entity.Property(a => a.CreatedAt).IsRequired();

            entity.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(a => a.UserId);
        });

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersDbContext).Assembly);
    }
}