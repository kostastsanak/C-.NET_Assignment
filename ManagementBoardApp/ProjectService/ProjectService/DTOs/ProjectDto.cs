using System.ComponentModel.DataAnnotations;

namespace ProjectService.DTOs
{
    public class CreateProjectDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string OwnerName { get; set; } = string.Empty;

        [Range(0, 100)]
        public int Progress { get; set; } = 0;

        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
    }

    // Partial update DTO - all fields optional
    public class UpdateProjectDto
    {
        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? OwnerName { get; set; }

        [Range(0, 100)]
        public int? Progress { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
    }

    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public int Progress { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Populated by aggregator endpoint when retrieving project with tasks
        public List<TaskSummaryDto>? Tasks { get; set; }
    }

    // Task summary DTO from TaskService for aggregation
    public class TaskSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Progress { get; set; }
    }
}
