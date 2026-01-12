using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using VentaDirecta.Application.DTOs;

namespace VentaDirecta.Api.Services;

public class RabbitMqPublisher
{
    private readonly IConfiguration _configuration;

    public RabbitMqPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Publish(SellerImportMessage message)
    {
        var host = _configuration["RabbitMQ:Host"] ?? "rabbitmq";
        var user = _configuration["RabbitMQ:User"] ?? _configuration["RabbitMQ__User"] ?? "guest";
        var pass = _configuration["RabbitMQ:Password"] ?? _configuration["RabbitMQ__Password"] ?? "guest";
        var queue = _configuration["RabbitMQ:Queue"] ?? _configuration["RabbitMQ__Queue"] ?? "seller-import";

        var factory = new ConnectionFactory
        {
            HostName = host,
            UserName = user,
            Password = pass,
            DispatchConsumersAsync = true
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: queue,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        var props = channel.CreateBasicProperties();
        props.Persistent = true;
        props.Headers = props.Headers ?? new Dictionary<string, object>();
        props.Headers["x-attempts"] = 0;

        channel.BasicPublish(
            exchange: "",
            routingKey: queue,
            basicProperties: props,
            body: body
        );
    }
}
