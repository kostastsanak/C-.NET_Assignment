using Microsoft.Extensions.Logging;
using ProjectService.DTOs;
using System.Text.Json;

namespace ProjectService.Services.External
{
    /// <summary>
    /// HTTP client for calling TaskService endpoints
    /// Implements synchronous inter-service communication for data aggregation
    /// </summary>
    public class TaskServiceClient : ITaskServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TaskServiceClient> _logger;

        public TaskServiceClient(HttpClient httpClient, ILogger<TaskServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Calls TaskService to get task summaries for a specific project
        /// This enables the aggregator endpoint functionality
        /// </summary>
        /// <param name="projectId">The project ID to retrieve tasks for</param>
        /// <returns>Collection of task summaries or empty list if service unavailable</returns>
        public async Task<IEnumerable<TaskSummaryDto>> GetTasksByProjectIdAsync(int projectId)
        {
            try
            {
                _logger.LogDebug("Calling TaskService for project {ProjectId} tasks", projectId);

                // Call TaskService summary endpoint (lightweight response)
                var response = await _httpClient.GetAsync($"/api/task/project/{projectId}/summary");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();

                    // Configure JSON options for consistent deserialization
                    var jsonOptions = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var tasks = JsonSerializer.Deserialize<IEnumerable<TaskSummaryDto>>(jsonContent, jsonOptions);

                    _logger.LogInformation("Successfully retrieved {TaskCount} tasks for project {ProjectId}",
                        tasks?.Count() ?? 0, projectId);

                    return tasks ?? new List<TaskSummaryDto>();
                }
                else
                {
                    _logger.LogWarning("Failed to retrieve tasks for project {ProjectId}. StatusCode: {StatusCode}, Reason: {ReasonPhrase}",
                        projectId, response.StatusCode, response.ReasonPhrase);

                    return new List<TaskSummaryDto>();
                }
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                _logger.LogError("Timeout calling TaskService for project {ProjectId}", projectId);
                return new List<TaskSummaryDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error calling TaskService for project {ProjectId}: {Message}",
                    projectId, ex.Message);
                return new List<TaskSummaryDto>();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error for project {ProjectId}: {Message}",
                    projectId, ex.Message);
                return new List<TaskSummaryDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error calling TaskService for project {ProjectId}: {Message}",
                    projectId, ex.Message);
                return new List<TaskSummaryDto>();
            }
        }
    }
}
