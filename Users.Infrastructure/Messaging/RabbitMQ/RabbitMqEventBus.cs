using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using Users.Domain.Common;
using Users.Domain.Interfaces;
using Users.Infrastructure.Messaging.RabbitMQ.Configuration;
using Microsoft.Extensions.Options;

namespace Users.Infrastructure.Messaging.RabbitMQ;

public class RabbitMqEventBus : IEventBus, IDisposable
{
    private readonly RabbitMqSettings _settings;
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public RabbitMqEventBus(IOptions<RabbitMqSettings> settings)
    {
        _settings = settings.Value;

        var factory = new ConnectionFactory
        {
            HostName = _settings.HostName,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

        _channel.ExchangeDeclareAsync(
            exchange: _settings.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        ).GetAwaiter().GetResult();
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) 
        where TEvent : DomainEvent
    {
        var eventName = @event.GetType().Name;
        Console.WriteLine($"🔔 [RabbitMQ] Publicando evento: {eventName}");
        
        var message = JsonSerializer.Serialize(@event);
        Console.WriteLine($"🔔 [RabbitMQ] Mensaje serializado: {message.Substring(0, Math.Min(100, message.Length))}...");
        
        var body = Encoding.UTF8.GetBytes(message);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            Type = eventName
        };

        await _channel.BasicPublishAsync(
            exchange: _settings.ExchangeName,
            routingKey: eventName,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken
        );
        
        Console.WriteLine($"✅ [RabbitMQ] Evento {eventName} publicado a exchange: {_settings.ExchangeName}");
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}