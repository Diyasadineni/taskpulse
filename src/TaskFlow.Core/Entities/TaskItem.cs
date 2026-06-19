namespace TaskFlow.Core.Entities;

// Named TaskState (not TaskStatus) to avoid colliding with System.Threading.Tasks.TaskStatus,
// which is brought in implicitly via <ImplicitUsings>enable</ImplicitUsings>.
public enum TaskState { Todo, InProgress, Review, Done }
public enum TaskPriority { Low, Medium, High, Critical }

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskState Status { get; set; } = TaskState.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Salesforce-style external reference field
    public string? SalesforceRecordId { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int? AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }
}
