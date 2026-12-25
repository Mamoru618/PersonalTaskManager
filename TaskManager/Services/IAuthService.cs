using TaskManager.Models;

namespace TaskManager.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string login, string password);
    Task<User?> RegisterAsync(string login, string password);
}