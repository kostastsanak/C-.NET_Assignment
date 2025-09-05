using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace ProjectService.Services
{
    /// <summary>
    /// Service for publishing events to RabbitMQ message broker
    /// Handles asynchronous inter-service communication
    /// </summary>
    public class RabbitMQService : IRabbitMQService, IDisposable
    {
        private readonly IConnection _connection;
        private readonly RabbitMQ.Client.IModel _channel; // Fully qualified to avoid EF Core conflict
        private readonly ILogger<RabbitMQService> _logger;

        public RabbitMQService(IConfiguration configuration, ILogger<RabbitMQService> logger)
        {
            _logger = logger;

            // Create RabbitMQ connection factory from configuration
            var factory = new ConnectionFactory()
            {
                HostName = configuration["RabbitMQ:Host"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:Username"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };

            try
            {
                // Establish connection and channel
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Declare exchange for project events (ensures it exists)
                _channel.ExchangeDeclare(exchange: "project_events", type: ExchangeType.Topic);

                _logger.LogInformation("RabbitMQ connection established successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to establish RabbitMQ connection");
                throw;
            }
        }

        /// <summary>
        /// Publishes ProjectDeleted event for TaskService to consume
        /// This enables loose coupling between microservices
        /// </summary>
        public async Task PublishProjectDeletedEventAsync(int projectId)
        {
            try
            {
                // Create event payload
                var eventData = new
                {
                    ProjectId = projectId,
                    EventType = "ProjectDeleted",
                    Timestamp = DateTime.UtcNow,
                    ServiceName = "ProjectService"
                };

                var message = JsonSerializer.Serialize(eventData);
                var body = Encoding.UTF8.GetBytes(message);

                // Publish message to exchange with specific routing key
                _channel.BasicPublish(
                    exchange: "project_events",
                    routingKey: "project.deleted",
                    basicProperties: null,
                    body: body);

                _logger.LogInformation("Published ProjectDeleted event for project {ProjectId}", projectId);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish ProjectDeleted event for project {ProjectId}", projectId);
                throw; // Re-throw to let caller handle the error
            }
        }

        /// <summary>
        /// Cleanup RabbitMQ resources
        /// </summary>
        public void Dispose()
        {
            try
            {
                _channel?.Close();
                _connection?.Close();
                _channel?.Dispose();
                _connection?.Dispose();

                _logger.LogInformation("RabbitMQ connection disposed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing RabbitMQ connection");
            }
        }
    }
}
