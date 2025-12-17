using Confluent.Kafka;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;
using System.Text.Json;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : Controller
    {
        private readonly OrderProducerService _producer;

        public OrdersController(OrderProducerService producer)
        {
            _producer = producer;
        }

        [HttpPost]
        public async Task<IActionResult> Index(OrderCreatedEvent orderData)
        {
            await _producer.PublishOrderCreatedAsync(orderData);
            return Ok("order created successfully!");
        }

    }
}
