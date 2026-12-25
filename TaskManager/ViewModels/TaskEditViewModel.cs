using System.Collections.ObjectModel;
using System.Windows.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class TaskEditViewModel(ITaskService taskService, ICategoryService categoryService) : BaseViewModel
{
    private int _userId;
    private TaskItem? _editingTask;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private TaskPriority _priority = TaskPriority.Medium;
    private DateTime? _dueDate;
    private Category? _selectedCategory;
    private string _errorMessage = string.Empty;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public TaskPriority Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set => SetProperty(ref _dueDate, value);
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    public ObservableCollection<Category> Categories { get; } = [];

    public Array Priorities => Enum.GetValues<TaskPriority>();

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public event Action? SaveSucceeded;
    public event Action? CancelRequested;

    public ICommand SaveCommand => new RelayCommand(async _ => await SaveAsync());
    public ICommand CancelCommand => new RelayCommand(_ => CancelRequested?.Invoke());

    public async Task LoadAsync(int userId, TaskItem? task)
    {
        _userId = userId;
        _editingTask = task;

        Categories.Clear();
        var cats = await categoryService.GetCategoriesAsync(userId);
        foreach (var c in cats)
            Categories.Add(c);

        if (task is null)
        {
            Title = string.Empty;
            Description = string.Empty;
            Priority = TaskPriority.Medium;
            DueDate = DateTime.Today;
            SelectedCategory = null;
            ErrorMessage = string.Empty;
            return;
        }

        Title = task.Title;
        Description = task.Description;
        Priority = task.Priority;
        DueDate = task.DueDate;
        SelectedCategory = Categories.FirstOrDefault(c => c.Id == task.CategoryId);
    }

    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "Введите название задачи";
            return;
        }

        var task = _editingTask ?? new TaskItem
        {
            UserId = _userId,
            CreatedAt = DateTime.Now
        };

        task.Title = Title.Trim();
        task.Description = Description.Trim();
        task.Priority = Priority;
        task.DueDate = DueDate;
        task.CategoryId = SelectedCategory?.Id;

        await taskService.SaveTaskAsync(task);
        SaveSucceeded?.Invoke();
    }
}