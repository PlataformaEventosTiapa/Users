namespace Users.Infrastructure.Messaging.RabbitMQ.Configuration;

public class RabbitMqSettings
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string ExchangeName { get; set; } = "authentication-events";
    public string QueueName { get; set; } = "users-service-queue";
}