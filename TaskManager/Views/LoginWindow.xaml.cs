using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.LoginSucceeded += OnLoginSucceeded;
        _viewModel.RegisterRequested += OnRegisterRequested;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _viewModel.Password = PasswordBox.Password;
    }

    private async void OnLoginSucceeded(User user)
    {
        var mainWindow = App.Services.GetRequiredService<MainWindow>();
        await mainWindow.InitializeAsync(user);
        mainWindow.Show();
        Close();
    }

    private void OnRegisterRequested()
    {
        var registerWindow = App.Services.GetRequiredService<RegisterWindow>();
        registerWindow.Owner = this;
        registerWindow.ShowDialog();
    }
}