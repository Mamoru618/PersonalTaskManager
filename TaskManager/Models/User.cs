using System.Windows.Controls;

namespace TaskManager.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<TaskItem> Tasks { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
}