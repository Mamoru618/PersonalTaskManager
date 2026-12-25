using System.Windows.Input;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class RegisterViewModel(IAuthService authService) : BaseViewModel
{
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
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

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public event Action? Registered;
    public event Action? CancelRequested;

    public ICommand RegisterCommand => new RelayCommand(async _ => await RegisterAsync());
    public ICommand CancelCommand => new RelayCommand(_ => CancelRequested?.Invoke());

    private async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните логин и пароль";
            return;
        }

        if (Password.Length < 4)
        {
            ErrorMessage = "Пароль должен быть не короче 4 символов";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return;
        }

        var user = await authService.RegisterAsync(Login.Trim(), Password);
        if (user is null)
        {
            ErrorMessage = "Пользователь с таким логином уже существует";
            return;
        }

        Registered?.Invoke();
    }
}