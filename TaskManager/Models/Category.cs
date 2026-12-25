using System.Windows.Controls;

namespace TaskManager.Models;

// Категория задач пользователя
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int UserId { get; set; }
    public User? User { get; set; }

    public List<TaskItem> Tasks { get; set; } = [];
}