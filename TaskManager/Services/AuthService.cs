using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services;

public class AuthService(IDbContextFactory<AppDbContext> dbFactory) : IAuthService
{
    public async Task<User?> LoginAsync(string login, string password)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Login == login);
        return user is not null && PasswordHasher.VerifyPassword(password, user.PasswordHash)
            ? user
            : null;
    }

    public async Task<User?> RegisterAsync(string login, string password)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        if (await db.Users.AnyAsync(u => u.Login == login))
            return null;

        var user = new User
        {
            Login = login,
            PasswordHash = PasswordHasher.HashPassword(password),
            CreatedAt = DateTime.Now
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}