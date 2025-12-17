using Confluent.Kafka;
using Microsoft.Extensions.Hosting;

namespace EmailService.Services
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<Null, string> _consumer;

        public KafkaConsumerService()
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:29092",
                GroupId = "email-service-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<Null, string>(config).Build();
            _consumer.Subscribe("order-created");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    Console.WriteLine($"📧 Email sent for: {consumeResult.Message.Value}");
                }
            }
            catch (OperationCanceledException)
            {
                // App is shutting down
            }
            finally
            {
                _consumer.Close();
            }

            return Task.CompletedTask;
        }
    }
}
