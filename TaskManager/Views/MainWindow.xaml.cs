using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.AddTaskRequested += OnAddTaskRequested;
        _viewModel.EditTaskRequested += OnEditTaskRequested;
        _viewModel.LogoutRequested += OnLogoutRequested;
    }

    public async Task InitializeAsync(User user)
    {
        Tag = user.Id;
        await _viewModel.InitializeAsync(user);
    }

    private async Task OnAddTaskRequested()
    {
        var window = App.Services.GetRequiredService<TaskEditWindow>();
        window.Owner = this;
        await window.InitializeAsync((int)Tag, null);
        if (window.ShowDialog() == true)
            await _viewModel.ReloadTasksAsync();
    }

    private async Task OnEditTaskRequested(TaskItem task)
    {
        var window = App.Services.GetRequiredService<TaskEditWindow>();
        window.Owner = this;
        await window.InitializeAsync((int)Tag, task);
        if (window.ShowDialog() == true)
            await _viewModel.ReloadTasksAsync();
    }

    private void OnLogoutRequested()
    {
        var loginWindow = App.Services.GetRequiredService<LoginWindow>();
        Application.Current.MainWindow = loginWindow;
        loginWindow.Show();
        Close();
    }
}