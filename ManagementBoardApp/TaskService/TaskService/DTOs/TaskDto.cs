using System.ComponentModel.DataAnnotations;
using TaskService.Models;

namespace TaskService.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int ParentProjectId { get; set; }

        [Range(0, 100)]
        public int Progress { get; set; } = 0;

        [Required]
        public Models.TaskStatus Status { get; set; } = Models.TaskStatus.TODO; // Fully qualified

        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
    }

    // Partial update DTO - all fields optional
    public class UpdateTaskDto
    {
        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, 100)]
        public int? Progress { get; set; }

        public Models.TaskStatus? Status { get; set; } // Fully qualified
        public DateTime? StartDate { get; set; }
        public DateTime? FinishDate { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ParentProjectId { get; set; }
        public int Progress { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // Lightweight DTO used by ProjectService for aggregation
    public class TaskSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int Progress { get; set; }
    }
}
