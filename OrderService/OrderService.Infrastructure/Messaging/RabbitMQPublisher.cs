using RabbitMQ.Client;
using System.Text;
using OrderService.Application.Interfaces;

namespace OrderService.Infrastructure.Messaging;

public class RabbitMQPublisher : IMessagePublisher
{
    public void Publish(string queue, string message)
    {
        try
        {
            var factory = new ConnectionFactory()
            {
                HostName = "rabbitmq"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue, false, false, false);

            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublish("", queue, null, body);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"RabbitMQ Error: {ex.Message}");
        }
    }
}