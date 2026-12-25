using System.Windows;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Views;

public partial class TaskEditWindow : Window
{
    private readonly TaskEditViewModel _viewModel;

    public TaskEditWindow(TaskEditViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.SaveSucceeded += () =>
        {
            DialogResult = true;
            Close();
        };
        _viewModel.CancelRequested += () =>
        {
            DialogResult = false;
            Close();
        };
    }

    public async Task InitializeAsync(int userId, TaskItem? task)
    {
        Title = task is null ? "Новая задача" : "Редактирование задачи";
        await _viewModel.LoadAsync(userId, task);
    }
}