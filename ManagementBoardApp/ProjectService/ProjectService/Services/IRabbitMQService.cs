namespace ProjectService.Services
{
    /// <summary>
    /// Interface for RabbitMQ messaging operations
    /// </summary>
    public interface IRabbitMQService
    {
        /// <summary>
        /// Publishes a ProjectDeleted event to notify other services
        /// </summary>
        /// <param name="projectId">ID of the deleted project</param>
        Task PublishProjectDeletedEventAsync(int projectId);
    }
}
