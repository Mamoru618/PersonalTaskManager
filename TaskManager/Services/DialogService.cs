using System.Windows;

namespace TaskManager.Services;

// Реализация диалогов через стандартный MessageBox (живёт во View-слое)
public class DialogService : IDialogService
{
    public bool Confirm(string message, string title)
        => MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;
}