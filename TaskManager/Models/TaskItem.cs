namespace TaskManager.Models;

// Приоритет задачи
public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3
}

// Задача пользователя
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}