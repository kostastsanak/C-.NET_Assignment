using Microsoft.EntityFrameworkCore;
using ProjectService.Data;
using ProjectService.DTOs;
using ProjectService.Models;
using ProjectService.Services.External;

namespace ProjectService.Services
{
    public class ProjectServiceImpl : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly ITaskServiceClient _taskServiceClient;
        private readonly IRabbitMQService _rabbitMQService;
        private readonly ILogger<ProjectServiceImpl> _logger;

        public ProjectServiceImpl(
            AppDbContext context,
            ITaskServiceClient taskServiceClient,
            IRabbitMQService rabbitMQService,
            ILogger<ProjectServiceImpl> logger)
        {
            _context = context;
            _taskServiceClient = taskServiceClient;
            _rabbitMQService = rabbitMQService;
            _logger = logger;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllProjectsAsync()
        {
            var projects = await _context.Projects.ToListAsync();
            return projects.Select(MapToResponseDto);
        }

        public async Task<ProjectResponseDto?> GetProjectByIdAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            return project != null ? MapToResponseDto(project) : null;
        }

        public async Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto createProjectDto)
        {
            var project = new Project
            {
                Title = createProjectDto.Title,
                Description = createProjectDto.Description,
                OwnerName = createProjectDto.OwnerName,
                Progress = createProjectDto.Progress,
                StartDate = createProjectDto.StartDate,
                FinishDate = createProjectDto.FinishDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project created with ID: {ProjectId}", project.Id);
            return MapToResponseDto(project);
        }

        // Partial update - only updates provided fields
        public async Task<ProjectResponseDto?> UpdateProjectAsync(int id, UpdateProjectDto updateProjectDto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return null;

            if (!string.IsNullOrEmpty(updateProjectDto.Title))
                project.Title = updateProjectDto.Title;
            if (!string.IsNullOrEmpty(updateProjectDto.Description))
                project.Description = updateProjectDto.Description;
            if (!string.IsNullOrEmpty(updateProjectDto.OwnerName))
                project.OwnerName = updateProjectDto.OwnerName;
            if (updateProjectDto.Progress.HasValue)
                project.Progress = updateProjectDto.Progress.Value;
            if (updateProjectDto.StartDate.HasValue)
                project.StartDate = updateProjectDto.StartDate.Value;
            if (updateProjectDto.FinishDate.HasValue)
                project.FinishDate = updateProjectDto.FinishDate.Value;

            project.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project updated with ID: {ProjectId}", project.Id);
            return MapToResponseDto(project);
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            // Send async message for ProjectDeleted event to TaskService
            await _rabbitMQService.PublishProjectDeletedEventAsync(id);

            _logger.LogInformation("Project deleted with ID: {ProjectId}", project.Id);
            return true;
        }

        // Aggregator endpoint - combines project data with related tasks from TaskService
        public async Task<ProjectResponseDto?> GetProjectWithTasksAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return null;

            var projectDto = MapToResponseDto(project);

            try
            {
                // Call TaskService to get related tasks
                var tasks = await _taskServiceClient.GetTasksByProjectIdAsync(id);
                projectDto.Tasks = tasks.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve tasks for project {ProjectId}", id);
                projectDto.Tasks = new List<TaskSummaryDto>();
            }

            return projectDto;
        }

        private static ProjectResponseDto MapToResponseDto(Project project)
        {
            return new ProjectResponseDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                OwnerName = project.OwnerName,
                Progress = project.Progress,
                StartDate = project.StartDate,
                FinishDate = project.FinishDate,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt
            };
        }
    }
}
