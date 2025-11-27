using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CustomerService.Infrastructure.MessageBus;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IModel _channel;
    private readonly string _queueName = "order_inventory_result";

    public RabbitMqConsumer(IModel channel)
    {
        _channel = channel;
        _channel.QueueDeclare(_queueName, durable: true, exclusive: false);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += (model, ea) =>
        {
            var body = Encoding.UTF8.GetString(ea.Body.ToArray());
            Console.WriteLine($"[CustomerService] RabbitMQ message: {body}");

            _channel.BasicAck(ea.DeliveryTag, false);
        };

        _channel.BasicConsume(_queueName, autoAck: false, consumer);

        return Task.CompletedTask;
    }
}
