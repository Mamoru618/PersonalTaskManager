using System.Windows;
using System.Windows.Controls;
using TaskManager.ViewModels;

namespace TaskManager.Views;

public partial class RegisterWindow : Window
{
    private readonly RegisterViewModel _viewModel;

    public RegisterWindow(RegisterViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.Registered += () =>
        {
            MessageBox.Show("Пользователь успешно зарегистрирован!", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        };
        _viewModel.CancelRequested += Close;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _viewModel.Password = PasswordBox.Password;
    }

    private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
    }
}