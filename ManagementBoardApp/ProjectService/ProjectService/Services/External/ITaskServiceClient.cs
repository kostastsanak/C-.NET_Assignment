using ProjectService.DTOs;

namespace ProjectService.Services.External
{
    /// <summary>
    /// Interface for HTTP communication with TaskService
    /// Enables synchronous REST calls between microservices
    /// </summary>
    public interface ITaskServiceClient
    {
        /// <summary>
        /// Retrieves task summaries for a specific project from TaskService
        /// Used by the aggregator endpoint to combine project and task data
        /// </summary>
        /// <param name="projectId">The project ID to get tasks for</param>
        /// <returns>Collection of task summaries</returns>
        Task<IEnumerable<TaskSummaryDto>> GetTasksByProjectIdAsync(int projectId);
    }
}
