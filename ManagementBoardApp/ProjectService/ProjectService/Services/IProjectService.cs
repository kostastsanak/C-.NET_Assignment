using ProjectService.DTOs;

namespace ProjectService.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectResponseDto>> GetAllProjectsAsync();
        Task<ProjectResponseDto?> GetProjectByIdAsync(int id);
        Task<ProjectResponseDto> CreateProjectAsync(CreateProjectDto createProjectDto);
        Task<ProjectResponseDto?> UpdateProjectAsync(int id, UpdateProjectDto updateProjectDto);
        Task<bool> DeleteProjectAsync(int id);

        // Aggregator endpoint - calls TaskService to get project with related tasks
        Task<ProjectResponseDto?> GetProjectWithTasksAsync(int id);
    }
}
