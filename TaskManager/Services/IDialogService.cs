namespace TaskManager.Services;

// Абстракция диалоговых окон, чтобы ViewModel не зависела от WPF
public interface IDialogService
{
    bool Confirm(string message, string title);
}