using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace TaskService.Services
{
    // Background service that listens for RabbitMQ events from ProjectService
    public class RabbitMQEventListener : BackgroundService
    {
        private readonly IConnection _connection;
        private readonly RabbitMQ.Client.IModel _channel; // Fully qualified
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RabbitMQEventListener> _logger;

        public RabbitMQEventListener(IConfiguration configuration, IServiceProvider serviceProvider, ILogger<RabbitMQEventListener> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;

            var factory = new ConnectionFactory()
            {
                HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:Username"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Set up exchange and queue for project events
            _channel.ExchangeDeclare(exchange: "project_events", type: ExchangeType.Topic);
            _channel.QueueDeclare(queue: "task_service_project_events", durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind(queue: "task_service_project_events", exchange: "project_events", routingKey: "project.deleted");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var eventData = JsonSerializer.Deserialize<JsonElement>(message);

                    // Handle ProjectDeleted events
                    if (eventData.TryGetProperty("EventType", out var eventType) &&
                        eventType.GetString() == "ProjectDeleted" &&
                        eventData.TryGetProperty("ProjectId", out var projectIdElement))
                    {
                        var projectId = projectIdElement.GetInt32();
                        await HandleProjectDeletedEvent(projectId);

                        _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                        _logger.LogInformation("Successfully processed ProjectDeleted event for project {ProjectId}", projectId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing RabbitMQ message");
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                }
            };

            _channel.BasicConsume(queue: "task_service_project_events", autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        // Delete all tasks when a project is deleted
        private async Task HandleProjectDeletedEvent(int projectId)
        {
            using var scope = _serviceProvider.CreateScope();
            var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

            await taskService.DeleteTasksByProjectIdAsync(projectId);
            _logger.LogInformation("Deleted tasks for project {ProjectId} due to ProjectDeleted event", projectId);
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            _channel?.Dispose();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}
