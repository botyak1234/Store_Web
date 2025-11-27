using RabbitMQ.Client;

namespace OrderService.Infrastructure.MessageBus;

public static class RabbitMqSagaConfigurator
{
    public static void Configure(IModel channel)
    {
        channel.ExchangeDeclare("order_exchange", ExchangeType.Direct, durable: true);
        channel.QueueDeclare("reserve_inventory", durable: true, exclusive: false);
        channel.QueueBind("reserve_inventory", "order_exchange", "order.reserve_inventory");

        channel.ExchangeDeclare("inventory_exchange", ExchangeType.Direct, durable: true);
        channel.QueueDeclare("order_inventory_result", durable: true, exclusive: false);
        channel.QueueBind("order_inventory_result", "inventory_exchange", "inventory.result");
    }
}
