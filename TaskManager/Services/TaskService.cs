using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services;

public class TaskService(IDbContextFactory<AppDbContext> dbFactory) : ITaskService
{
    public async Task<List<TaskItem>> GetTasksAsync(
        int userId,
        int filterIndex,
        string searchText,
        string sortOption,
        int? categoryId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var now = DateTime.Now;

        IQueryable<TaskItem> query = db.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.UserId == userId);

        // Фильтр по статусу: 0-Все, 1-Активные, 2-Выполненные, 3-Просроченные
        query = filterIndex switch
        {
            1 => query.Where(t => !t.IsCompleted),
            2 => query.Where(t => t.IsCompleted),
            3 => query.Where(t => !t.IsCompleted && t.DueDate != null && t.DueDate < now),
            _ => query
        };

        if (categoryId is > 0)
            query = query.Where(t => t.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(searchText))
            query = query.Where(t => EF.Functions.Like(t.Title, $"%{searchText}%"));

        query = sortOption switch
        {
            "По дедлайну" => query.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate),
            "По приоритету" => query.OrderByDescending(t => t.Priority),
            "По названию" => query.OrderBy(t => t.Title),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        return await query.ToListAsync();
    }

    public async Task SaveTaskAsync(TaskItem task)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        if (task.Id == 0)
            db.Tasks.Add(task);
        else
            db.Tasks.Update(task);

        await db.SaveChangesAsync();
    }

    public async Task DeleteTaskAsync(int taskId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Tasks.Where(t => t.Id == taskId).ExecuteDeleteAsync();
    }

    public async Task SetCompletedAsync(int taskId, bool isCompleted)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Tasks
            .Where(t => t.Id == taskId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsCompleted, isCompleted));
    }

    public async Task<(int Total, int Completed, int Overdue)> GetStatsAsync(int userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var now = DateTime.Now;

        var total = await db.Tasks.CountAsync(t => t.UserId == userId);
        var completed = await db.Tasks.CountAsync(t => t.UserId == userId && t.IsCompleted);
        var overdue = await db.Tasks.CountAsync(t =>
            t.UserId == userId && !t.IsCompleted && t.DueDate != null && t.DueDate < now);

        return (total, completed, overdue);
    }
}