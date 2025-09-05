using System.ComponentModel.DataAnnotations;

namespace TaskService.Models
{
    public class Task
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        // Foreign key to parent project
        [Required]
        public int ParentProjectId { get; set; }
        
        [Range(0, 100)]
        public int Progress { get; set; } = 0;
        
        [Required]
        public TaskStatus Status { get; set; } = TaskStatus.TODO;
        
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    // Task workflow statuses following Kanban pattern
    public enum TaskStatus
    {
        TODO,
        IN_PROGRESS,
        IN_REVIEW,
        DONE
    }
}
