// Users.Infrastructure/Extensions/ServiceCollectionExtensions.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Users.Application.Consumers;
using Users.Domain.Interfaces;
using Users.Infrastructure.Keycloak;
using Users.Infrastructure.Messaging.RabbitMQ;
using Users.Infrastructure.Messaging.RabbitMQ.Configuration;
using Users.Infrastructure.Persistence.PostgreSQL;
using Users.Infrastructure.Persistence.PostgreSQL.Repositories;

namespace Users.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        //  POSTGRESQL
        services.AddDbContext<UsersDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("UsersDatabase"),
                b => b.MigrationsAssembly(typeof(UsersDbContext).Assembly.FullName)));

        //  REPOSITORIES
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserPreferencesRepository, UserPreferencesRepository>();
        services.AddScoped<IUserActivityRepository, UserActivityRepository>();
        services.AddScoped<IUserAddressRepository, UserAddressRepository>();

        //  APPLICATION CONSUMERS
        services.AddScoped<UserProfileUpdatedConsumer>();

        //  KEYCLOAK SERVICE 
        services.Configure<KeycloakSettings>(configuration.GetSection("Keycloak"));
        services.AddHttpClient<IKeycloakService, KeycloakService>();

        //  RABBITMQ
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMQ"));
        services.AddSingleton<IEventBus, RabbitMqEventBus>();

        
        //  BACKGROUND SERVICE - CONSUMER
        
        services.AddHostedService<UserRegisteredEventConsumer>();

        return services;
    }
}