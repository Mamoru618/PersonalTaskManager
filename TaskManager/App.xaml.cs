using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Data;
using TaskManager.Services;
using TaskManager.ViewModels;
using TaskManager.Views;

namespace TaskManager;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Фабрика DbContext (безопасно для async/WPF)
        services.AddDbContextFactory<AppDbContext>(opt =>
            opt.UseSqlite("Data Source=taskmanager.db"));

        // Сервисы
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<ITaskService, TaskService>();
        services.AddSingleton<ICategoryService, CategoryService>();
        services.AddSingleton<IDialogService, DialogService>();

        // ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<TaskEditViewModel>();

        // Окна
        services.AddTransient<LoginWindow>();
        services.AddTransient<RegisterWindow>();
        services.AddTransient<MainWindow>();
        services.AddTransient<TaskEditWindow>();

        Services = services.BuildServiceProvider();

        // Автосоздание БД и начальных данных
        var dbFactory = Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync();
        await DbInitializer.InitializeAsync(db);

        var loginWindow = Services.GetRequiredService<LoginWindow>();
        MainWindow = loginWindow;
        loginWindow.Show();
    }
}