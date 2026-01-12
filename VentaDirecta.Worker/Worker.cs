using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using VentaDirecta.Application.DTOs;
using VentaDirecta.Application.Interfaces;
using VentaDirecta.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace VentaDirecta.Worker;

public class Worker(IServiceScopeFactory _scopeFactory, IConfiguration _configuration) : BackgroundService
{
    private IConnection? _connection;
    private IModel? _channel;

    private readonly IServiceScopeFactory _scopeFactoryLocal = _scopeFactory;
    private readonly IConfiguration _configurationLocal = _configuration;

    private string GetQueueName()
    {
        var queueName = _configurationLocal["RabbitMQ:Queue"];
        if (string.IsNullOrWhiteSpace(queueName))
        {
            queueName = Environment.GetEnvironmentVariable("RABBITMQ_QUEUE") ?? "seller-import";
            Console.WriteLine($"--> WARNING: RabbitMQ:Queue no encontrada en IConfiguration. Usando fallback: '{queueName}'");
        }
        return queueName;
    }

    private ConnectionFactory BuildFactory()
    {
        var host = _configurationLocal["RabbitMQ:Host"] ?? "rabbitmq";
        var user = _configurationLocal["RabbitMQ:User"] ?? _configurationLocal["RabbitMQ__User"] ?? "guest";
        var pass = _configurationLocal["RabbitMQ:Password"] ?? _configurationLocal["RabbitMQ__Password"] ?? "guest";

        return new ConnectionFactory
        {
            HostName = host,
            UserName = user,
            Password = pass,
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10),

            RequestedConnectionTimeout = TimeSpan.FromSeconds(5), // 👈 CLAVE
        };

    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        // Create connection with retry/backoff (does not block application startup)
        var factory = BuildFactory();
        int attempt = 0;
        while (_connection == null && attempt < 10 && !stoppingToken.IsCancellationRequested)
        {
            try
            {
                attempt++;
                _connection = factory.CreateConnection();

            }
            catch (Exception)
            {
                var delay = Math.Min(20000, 5000 * (int)Math.Pow(2, attempt - 1)); // 5s,10s,20s...
                Console.WriteLine($"--> RabbitMQ connect failed. Retry {attempt}/10 in {delay}ms...");
                await Task.Delay(delay, stoppingToken).ContinueWith(_ => { });
            }
        }

        if (_connection == null)
            throw new Exception("No se pudo conectar a RabbitMQ después de varios intentos.");

        _channel = _connection.CreateModel();

        var queueName = GetQueueName();

   
        _channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false);

    
        var dlq = queueName + "-dlq";
        _channel.QueueDeclare(queue: dlq, durable: true, exclusive: false, autoDelete: false);


        var retrySpecs = new List<(string name, int ttl)>
        {
            (queueName + "-retry-1", 5_000),    
            (queueName + "-retry-2", 30_000),   
            (queueName + "-retry-3", 120_000)  
        };

        foreach (var (name, ttl) in retrySpecs)
        {
            var args = new Dictionary<string, object>
            {
                { "x-dead-letter-exchange", "" },
                { "x-dead-letter-routing-key", queueName },
                { "x-message-ttl", ttl }
            };
            _channel.QueueDeclare(queue: name, durable: true, exclusive: false, autoDelete: false, arguments: args);
        }

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (sender, ea) => await ProcessMessageAsync(sender, ea);

        _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);
        Console.WriteLine($">>> WORKER CONSUMING QUEUE {queueName} <<<");


        stoppingToken.Register(() =>
        {
            try { _channel?.Close(); } catch { }
            try { _connection?.Close(); } catch { }
        });

        // Keep running
        await Task.Delay(Timeout.Infinite, stoppingToken);

    }

    private int ReadAttempts(IBasicProperties props)
    {
        if (props?.Headers != null && props.Headers.TryGetValue("x-attempts", out var raw))
        {
            if (raw is byte[] b)
            {
                var s = Encoding.UTF8.GetString(b);
                if (int.TryParse(s, out var r)) return r;
            }
            else if (raw is int i) return i;
            else if (raw is long l) return (int)l;
        }
        return 0;
    }

    private bool IsUniqueViolation(Exception ex)
    {
        var e = ex;
        while (e != null)
        {
            var msg = e.Message ?? "";
            if (msg.Contains("IX_Sellers_Email") || msg.Contains("duplicate") || msg.Contains("Cannot insert duplicate key"))
                return true;
            e = e.InnerException;
        }
        return false;
    }

    private async Task ProcessMessageAsync(object sender, BasicDeliverEventArgs args)
    {
        using var scope = _scopeFactoryLocal.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ISellerRepository>();

        try
        {
            var json = Encoding.UTF8.GetString(args.Body.ToArray());
            var message = JsonSerializer.Deserialize<SellerImportMessage>(json)!;

            if (await repository.ExistsByEmailAsync(message.Email))
            {
                _channel!.BasicAck(args.DeliveryTag, false);
                return;
            }

            var seller = new Seller(message.FullName, message.Email, message.Phone);

            await repository.AddAsync(seller);

            try
            {
                await repository.SaveChangesAsync();
                _channel!.BasicAck(args.DeliveryTag, false);
                return;
            }
            catch (Exception saveEx) when (IsUniqueViolation(saveEx))
            {

                Console.WriteLine("--> Duplicate insert detected, treating as success (idempotent).");
                _channel!.BasicAck(args.DeliveryTag, false);
                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"--> ERROR processing message: {ex.Message}");

            try
            {
                var attempts = ReadAttempts(args.BasicProperties);
                attempts++;

                var queueName = GetQueueName();

                if (attempts <= 3)
                {

                    var retryQueue = queueName + $"-retry-{attempts}";
                    var props = _channel!.CreateBasicProperties();
                    props.Persistent = true;
                    props.Headers = props.Headers ?? new Dictionary<string, object>();
                    props.Headers["x-attempts"] = attempts;

                    _channel.BasicPublish(exchange: "", routingKey: retryQueue, basicProperties: props, body: args.Body.ToArray());
                    Console.WriteLine($"--> Published to retry queue '{retryQueue}' attempt {attempts}");
                }
                else
                {
  
                    var dlq = queueName + "-dlq";
                    var props = _channel!.CreateBasicProperties();
                    props.Persistent = true;
                    props.Headers = props.Headers ?? new Dictionary<string, object>();
                    props.Headers["x-attempts"] = attempts;

                    _channel.BasicPublish("", dlq, props, args.Body.ToArray());
                    Console.WriteLine($"--> Message moved to DLQ '{dlq}' after {attempts} attempts");
                }


                _channel!.BasicAck(args.DeliveryTag, false);
            }
            catch (Exception closeEx)
            {
                Console.WriteLine($"--> ERROR handling failure: {closeEx.Message}");
                try { _channel!.BasicNack(args.DeliveryTag, false, false); } catch { }
            }
        }
    }

    public override void Dispose()
    {
        try { if (_channel != null && _channel.IsOpen) _channel.Close(); } catch { }
        try { if (_connection != null && _connection.IsOpen) _connection.Close(); } catch { }
        base.Dispose();
    }
}