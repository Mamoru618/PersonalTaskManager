using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class MainViewModel(ITaskService taskService, ICategoryService categoryService) : BaseViewModel
{
    private User? _currentUser;
    private TaskItem? _selectedTask;
    private Category? _selectedCategoryFilter;
    private Category? _selectedCategoryForManage;
    private string _newCategoryName = string.Empty;
    private string _searchText = string.Empty;
    private string _selectedSort = "По дате (новые)";
    private int _filterIndex;
    private int _totalCount;
    private int _completedCount;
    private int _overdueCount;
    private bool _isLoading;

    public ObservableCollection<TaskItem> Tasks { get; } = [];
    public ObservableCollection<Category> Categories { get; } = [];
    public ObservableCollection<Category> FilterCategories { get; } = [];

    public string[] SortOptions { get; } =
    [
        "По дате (новые)",
        "По дедлайну",
        "По приоритету",
        "По названию"
    ];

    public string CurrentUserLogin => _currentUser?.Login ?? string.Empty;

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    public Category? SelectedCategoryFilter
    {
        get => _selectedCategoryFilter;
        set
        {
            if (SetProperty(ref _selectedCategoryFilter, value) && !_isLoading)
                _ = ReloadTasksAsync();
        }
    }

    public Category? SelectedCategoryForManage
    {
        get => _selectedCategoryForManage;
        set => SetProperty(ref _selectedCategoryForManage, value);
    }

    public string NewCategoryName
    {
        get => _newCategoryName;
        set => SetProperty(ref _newCategoryName, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value) && !_isLoading)
                _ = ReloadTasksAsync();
        }
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set
        {
            if (SetProperty(ref _selectedSort, value) && !_isLoading)
                _ = ReloadTasksAsync();
        }
    }

    public int FilterIndex
    {
        get => _filterIndex;
        set
        {
            if (SetProperty(ref _filterIndex, value) && !_isLoading)
                _ = ReloadTasksAsync();
        }
    }

    public int TotalCount
    {
        get => _totalCount;
        set => SetProperty(ref _totalCount, value);
    }

    public int CompletedCount
    {
        get => _completedCount;
        set => SetProperty(ref _completedCount, value);
    }

    public int OverdueCount
    {
        get => _overdueCount;
        set => SetProperty(ref _overdueCount, value);
    }

    public event Func<Task>? AddTaskRequested;
    public event Func<TaskItem, Task>? EditTaskRequested;
    public event Action? LogoutRequested;

    public ICommand AddTaskCommand => new RelayCommand(async _ => await (AddTaskRequested?.Invoke() ?? Task.CompletedTask));
    public ICommand EditTaskCommand => new RelayCommand(async _ =>
    {
        if (SelectedTask is not null && EditTaskRequested is not null)
            await EditTaskRequested.Invoke(SelectedTask);
    });

    public ICommand DeleteTaskCommand => new RelayCommand(async _ => await DeleteTaskAsync());
    public ICommand ToggleTaskCommand => new RelayCommand(async p => await ToggleTaskAsync(p as TaskItem));
    public ICommand AddCategoryCommand => new RelayCommand(async _ => await AddCategoryAsync());
    public ICommand RenameCategoryCommand => new RelayCommand(async _ => await RenameCategoryAsync());
    public ICommand DeleteCategoryCommand => new RelayCommand(async _ => await DeleteCategoryAsync());
    public ICommand LogoutCommand => new RelayCommand(_ => LogoutRequested?.Invoke());

    public async Task InitializeAsync(User user)
    {
        _currentUser = user;
        OnPropertyChanged(nameof(CurrentUserLogin));
        await LoadAllAsync();
    }

    public async Task ReloadTasksAsync()
    {
        if (_currentUser is null)
            return;

        var categoryId = SelectedCategoryFilter is { Id: > 0 } ? SelectedCategoryFilter.Id : (int?)null;
        var list = await taskService.GetTasksAsync(
            _currentUser.Id,
            FilterIndex,
            SearchText.Trim(),
            SelectedSort,
            categoryId);

        Tasks.Clear();
        foreach (var t in list)
            Tasks.Add(t);

        var stats = await taskService.GetStatsAsync(_currentUser.Id);
        TotalCount = stats.Total;
        CompletedCount = stats.Completed;
        OverdueCount = stats.Overdue;
    }

    public async Task LoadAllAsync()
    {
        if (_currentUser is null)
            return;

        _isLoading = true;
        try
        {
            var cats = await categoryService.GetCategoriesAsync(_currentUser.Id);

            Categories.Clear();
            FilterCategories.Clear();

            var allOption = new Category { Id = 0, Name = "Все категории" };
            FilterCategories.Add(allOption);

            foreach (var c in cats)
            {
                Categories.Add(c);
                FilterCategories.Add(c);
            }

            SelectedCategoryFilter = allOption;
        }
        finally
        {
            _isLoading = false;
        }

        await ReloadTasksAsync();
    }

    private async Task DeleteTaskAsync()
    {
        if (SelectedTask is null)
            return;

        var result = MessageBox.Show(
            $"Удалить задачу «{SelectedTask.Title}»?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        await taskService.DeleteTaskAsync(SelectedTask.Id);
        SelectedTask = null;
        await ReloadTasksAsync();
    }

    private async Task ToggleTaskAsync(TaskItem? task)
    {
        if (task is null)
            return;

        await taskService.SetCompletedAsync(task.Id, !task.IsCompleted);
        await ReloadTasksAsync();
    }

    private async Task AddCategoryAsync()
    {
        if (_currentUser is null || string.IsNullOrWhiteSpace(NewCategoryName))
            return;

        await categoryService.AddCategoryAsync(_currentUser.Id, NewCategoryName.Trim());
        NewCategoryName = string.Empty;
        await LoadAllAsync();
    }

    private async Task RenameCategoryAsync()
    {
        if (_currentUser is null || SelectedCategoryForManage is null || SelectedCategoryForManage.Id == 0
            || string.IsNullOrWhiteSpace(NewCategoryName))
            return;

        await categoryService.RenameCategoryAsync(SelectedCategoryForManage.Id, NewCategoryName.Trim());
        NewCategoryName = string.Empty;
        await LoadAllAsync();
    }

    private async Task DeleteCategoryAsync()
    {
        if (_currentUser is null || SelectedCategoryForManage is null || SelectedCategoryForManage.Id == 0)
            return;

        var result = MessageBox.Show(
            $"Удалить категорию «{SelectedCategoryForManage.Name}»? Задачи останутся без категории.",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        await categoryService.DeleteCategoryAsync(SelectedCategoryForManage.Id);
        SelectedCategoryForManage = null;
        await LoadAllAsync();
    }
}