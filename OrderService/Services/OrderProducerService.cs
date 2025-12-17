using Confluent.Kafka;
using OrderService.Models;
using System.Text.Json;

namespace OrderService.Services
{
    public class OrderProducerService
    {
        private readonly IProducer<Null, string> _producer;

        public OrderProducerService(IProducer<Null, string> producer)
        {
            _producer = producer;
        }

        public Task PublishOrderCreatedAsync(OrderCreatedEvent order)
        {
            var message = JsonSerializer.Serialize(order);

            _producer.Produce(
                "order-created",
                new Message<Null, string> { Value = message },
                report =>
                {
                    if (report.Error.IsError)
                        Console.WriteLine($"Kafka error: {report.Error.Reason}");
                });

            return Task.CompletedTask;
        }
    }
}
