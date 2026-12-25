using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services;

public class CategoryService(IDbContextFactory<AppDbContext> dbFactory) : ICategoryService
{
    public async Task<List<Category>> GetCategoriesAsync(int userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Categories
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task AddCategoryAsync(int userId, string name)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Categories.Add(new Category { Name = name, UserId = userId });
        await db.SaveChangesAsync();
    }

    public async Task RenameCategoryAsync(int categoryId, string newName)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Categories
            .Where(c => c.Id == categoryId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Name, newName));
    }

    public async Task DeleteCategoryAsync(int categoryId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var category = await db.Categories.FindAsync(categoryId);
        if (category is null)
            return;

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
}