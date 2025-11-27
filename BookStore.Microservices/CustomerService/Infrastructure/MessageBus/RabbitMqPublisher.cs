using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;

namespace CustomerService.Infrastructure.MessageBus;

public class RabbitMqPublisher
{
    private readonly IModel _channel;

    public RabbitMqPublisher(IModel channel)
    {
        _channel = channel;
    }

    public void Publish(string exchange, string routingKey, object message)
    {
        _channel.ExchangeDeclare(exchange, ExchangeType.Direct, durable: true);

        var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(message));

        _channel.BasicPublish(
            exchange: exchange,
            routingKey: routingKey,
            basicProperties: null,
            body: body
        );
    }
}
