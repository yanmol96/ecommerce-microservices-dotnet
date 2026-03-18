using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using InventoryService.Infrastructure.Data;
using InventoryService.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryService.Infrastructure.Messaging;

public class RabbitMQConsumer
{
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitMQConsumer(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void Start()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };

        IConnection connection = null;
        IModel channel = null;

        int retries = 10;

        // Retry logic (critical for Docker startup timing)
        while (retries > 0)
        {
            try
            {
                Console.WriteLine("Connecting to RabbitMQ...");

                connection = factory.CreateConnection();
                channel = connection.CreateModel();

                Console.WriteLine("Connected to RabbitMQ!");
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RabbitMQ not ready, retrying... {ex.Message}");
                Thread.Sleep(3000);
                retries--;
            }
        }

        if (connection == null || channel == null)
        {
            throw new Exception("Failed to connect to RabbitMQ after retries.");
        }

        // Ensure queue exists
        channel.QueueDeclare(
            queue: "order.created",
            durable: false,
            exclusive: false,
            autoDelete: false
        );

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += async (model, ea) =>
        {
            try
            {
                var message = Encoding.UTF8.GetString(ea.Body.ToArray());

                Console.WriteLine($"Received message: {message}");

                var productName = message;

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var inventory = db.Inventories
                    .FirstOrDefault(i => i.ProductName == productName);

                if (inventory == null)
                {
                    Console.WriteLine($"Creating inventory for {productName}");

                    inventory = new Inventory
                    {
                        ProductName = productName,
                        Stock = 100
                    };

                    db.Inventories.Add(inventory);
                }
                else
                {
                    Console.WriteLine($"Updating inventory for {productName}");
                    inventory.Stock -= 1;
                }

                await db.SaveChangesAsync();

                Console.WriteLine("Inventory updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing message: {ex.Message}");
            }
        };

        channel.BasicConsume(
            queue: "order.created",
            autoAck: true,
            consumer: consumer
        );

        Console.WriteLine("RabbitMQ Consumer started and listening...");
    }
}