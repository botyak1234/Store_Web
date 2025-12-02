using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CatalogService.Infrastructure.MessageBus;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IModel _channel;
    private readonly string _exchange = "order_exchange";
    private readonly string _queueName = "order_inventory_result";
    private readonly string _routingKey = "order.inventory.result";

    public RabbitMqConsumer(IModel channel)
    {
        channel = channel;

        
        _channel.ExchangeDeclare(_exchange, ExchangeType.Direct, durable: true);

        
        _channel.QueueDeclare(_queueName, durable: true, exclusive: false);

        
        _channel.QueueBind(_queueName, _exchange, _routingKey);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += (model, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            Console.WriteLine($"[CatalogService] RabbitMQ message: {body}");

            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(_queueName, autoAck: false, consumer);

        return Task.CompletedTask;
    }
}
