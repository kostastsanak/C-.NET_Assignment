using TaskService.DTOs;

namespace TaskService.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync();
        Task<TaskResponseDto?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskResponseDto>> GetTasksByProjectIdAsync(int projectId);

        // Used by ProjectService for aggregation endpoints
        Task<IEnumerable<TaskSummaryDto>> GetTasksSummaryByProjectIdAsync(int projectId);

        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(int id);

        // Called when projects are deleted (maintains referential integrity)
        Task<bool> DeleteTasksByProjectIdAsync(int projectId);
    }
}
