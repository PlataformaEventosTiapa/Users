using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Users.Domain.Entities;
using Users.Domain.Interfaces;
using Users.Infrastructure.Messaging.RabbitMQ.Configuration;

namespace Users.Infrastructure.Messaging.RabbitMQ;

public class UserRegisteredEventConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly RabbitMqSettings _settings;
    private IConnection? _connection;
    private IChannel? _channel;

    public UserRegisteredEventConsumer(
        IServiceProvider serviceProvider,
        IOptions<RabbitMqSettings> settings)
    {
        _serviceProvider = serviceProvider;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(5000, stoppingToken);

        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password
        };

        _connection = await factory.CreateConnectionAsync(stoppingToken);
        _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await _channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: stoppingToken
        );

        await _channel.QueueDeclareAsync(
            queue: _settings.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken
        );

        await _channel.QueueBindAsync(
            queue: _settings.QueueName,
            exchange: _settings.ExchangeName,
            routingKey: "UserRegisteredEvent",
            cancellationToken: stoppingToken
        );

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            try
            {
                var userRegisteredEvent = JsonSerializer.Deserialize<UserRegisteredEventDto>(message);
                
                if (userRegisteredEvent != null)
                {
                    await ProcessUserRegisteredEventAsync(userRegisteredEvent);
                }

                await _channel.BasicAckAsync(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error procesando evento: {ex.Message}");
                await _channel.BasicNackAsync(ea.DeliveryTag, false, true);
            }
        };

        await _channel.BasicConsumeAsync(
            queue: _settings.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        await Task.CompletedTask;
    }

    private async Task ProcessUserRegisteredEventAsync(UserRegisteredEventDto eventDto)
    {
        using var scope = _serviceProvider.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var existingUser = await userRepository.GetByKeycloakIdAsync(eventDto.KeycloakId);
        
        if (existingUser == null)
        {
            var user = User.Create(
                eventDto.KeycloakId,
                eventDto.Username,
                eventDto.Email,
                eventDto.Username,
                ""
            );

            await userRepository.AddAsync(user);
            Console.WriteLine($" Usuario sincronizado: {eventDto.Username}");
        }
        else
        {
            Console.WriteLine($" Usuario ya existe: {eventDto.Username}");
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}

internal class UserRegisteredEventDto
{
    public Guid UserId { get; set; }
    public string KeycloakId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}