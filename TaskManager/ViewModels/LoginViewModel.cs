using System.Windows.Input;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class LoginViewModel(IAuthService authService) : BaseViewModel
{
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public event Action<User>? LoginSucceeded;
    public event Action? RegisterRequested;

    public ICommand LoginCommand => new RelayCommand(async _ => await LoginAsync());
    public ICommand OpenRegisterCommand => new RelayCommand(_ => RegisterRequested?.Invoke());

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        var user = await authService.LoginAsync(Login.Trim(), Password);
        if (user is null)
        {
            ErrorMessage = "Неверный логин или пароль";
            return;
        }

        LoginSucceeded?.Invoke(user);
    }
}