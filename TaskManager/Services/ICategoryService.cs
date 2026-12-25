using TaskManager.Models;

namespace TaskManager.Services;

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync(int userId);
    Task AddCategoryAsync(int userId, string name);
    Task RenameCategoryAsync(int categoryId, string newName);
    Task DeleteCategoryAsync(int categoryId);
}