using TaskManager.Models;

namespace TaskManager.Services;

public interface ITaskService
{
    Task<List<TaskItem>> GetTasksAsync(
        int userId,
        int filterIndex,
        string searchText,
        string sortOption,
        int? categoryId);

    Task SaveTaskAsync(TaskItem task);
    Task DeleteTaskAsync(int taskId);
    Task SetCompletedAsync(int taskId, bool isCompleted);
    Task<(int Total, int Completed, int Overdue)> GetStatsAsync(int userId);
}