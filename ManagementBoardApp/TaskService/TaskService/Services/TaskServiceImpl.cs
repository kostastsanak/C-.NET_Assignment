using Microsoft.EntityFrameworkCore;
using TaskService.Data;
using TaskService.DTOs;
using TaskService.Models;

namespace TaskService.Services
{
    public class TaskServiceImpl : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TaskServiceImpl> _logger;

        public TaskServiceImpl(AppDbContext context, ILogger<TaskServiceImpl> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks.OrderBy(t => t.CreatedAt).ToListAsync();
            return tasks.Select(MapToResponseDto);
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            return task != null ? MapToResponseDto(task) : null;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksByProjectIdAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ParentProjectId == projectId)
                .OrderBy(t => t.CreatedAt)
                .ToListAsync();

            return tasks.Select(MapToResponseDto);
        }

        // Optimized query for ProjectService - only selects needed fields
        public async Task<IEnumerable<TaskSummaryDto>> GetTasksSummaryByProjectIdAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ParentProjectId == projectId)
                .Select(t => new TaskSummaryDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Status = t.Status.ToString(),
                    Progress = t.Progress
                })
                .ToListAsync();

            return tasks;
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var task = new Models.Task
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                ParentProjectId = createTaskDto.ParentProjectId,
                Progress = createTaskDto.Progress,
                Status = createTaskDto.Status,
                StartDate = createTaskDto.StartDate,
                FinishDate = createTaskDto.FinishDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Task created with ID: {TaskId} for Project: {ProjectId}",
                task.Id, task.ParentProjectId);

            return MapToResponseDto(task);
        }

        // Partial update - only updates provided fields
        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return null;

            if (!string.IsNullOrEmpty(updateTaskDto.Title))
                task.Title = updateTaskDto.Title;
            if (!string.IsNullOrEmpty(updateTaskDto.Description))
                task.Description = updateTaskDto.Description;
            if (updateTaskDto.Progress.HasValue)
                task.Progress = updateTaskDto.Progress.Value;
            if (updateTaskDto.Status.HasValue)
                task.Status = updateTaskDto.Status.Value;
            if (updateTaskDto.StartDate.HasValue)
                task.StartDate = updateTaskDto.StartDate.Value;
            if (updateTaskDto.FinishDate.HasValue)
                task.FinishDate = updateTaskDto.FinishDate.Value;

            task.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Task updated with ID: {TaskId}", task.Id);
            return MapToResponseDto(task);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Task deleted with ID: {TaskId}", task.Id);
            return true;
        }

        // Batch deletion when projects are removed
        public async Task<bool> DeleteTasksByProjectIdAsync(int projectId)
        {
            var tasks = await _context.Tasks
                .Where(t => t.ParentProjectId == projectId)
                .ToListAsync();

            if (!tasks.Any()) return false;

            _context.Tasks.RemoveRange(tasks);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted {TaskCount} tasks for Project: {ProjectId}",
                tasks.Count, projectId);

            return true;
        }

        private static TaskResponseDto MapToResponseDto(Models.Task task)
        {
            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                ParentProjectId = task.ParentProjectId,
                Progress = task.Progress,
                Status = task.Status.ToString(),
                StartDate = task.StartDate,
                FinishDate = task.FinishDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
