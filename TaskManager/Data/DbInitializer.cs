using Microsoft.EntityFrameworkCore;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Data;

public static class DbInitializer
{
    // Создание БД и начальных данных
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync())
            return;

        var demoUser = new User
        {
            Login = "demo",
            PasswordHash = PasswordHasher.HashPassword("123456"),
            CreatedAt = DateTime.Now
        };
        db.Users.Add(demoUser);
        await db.SaveChangesAsync();

        var work = new Category { Name = "Работа", UserId = demoUser.Id };
        var personal = new Category { Name = "Личное", UserId = demoUser.Id };
        var study = new Category { Name = "Учёба", UserId = demoUser.Id };
        db.Categories.AddRange(work, personal, study);
        await db.SaveChangesAsync();

        db.Tasks.AddRange(
            new TaskItem
            {
                Title = "Подготовить отчёт за квартал",
                Description = "Свести таблицы и отправить руководителю",
                Priority = TaskPriority.High,
                DueDate = DateTime.Today.AddDays(1),
                IsCompleted = false,
                CreatedAt = DateTime.Now.AddDays(-1),
                UserId = demoUser.Id,
                CategoryId = work.Id
            },
            new TaskItem
            {
                Title = "Купить продукты",
                Description = "Молоко, хлеб, овощи",
                Priority = TaskPriority.Medium,
                DueDate = DateTime.Today,
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                UserId = demoUser.Id,
                CategoryId = personal.Id
            },
            new TaskItem
            {
                Title = "Прочитать главу по WPF",
                Description = "MVVM и привязки",
                Priority = TaskPriority.Low,
                DueDate = DateTime.Today.AddDays(-2),
                IsCompleted = true,
                CreatedAt = DateTime.Now.AddDays(-5),
                UserId = demoUser.Id,
                CategoryId = study.Id
            }
        );
        await db.SaveChangesAsync();
    }
}