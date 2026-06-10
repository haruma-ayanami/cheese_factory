using CommunityToolkit.Mvvm.Input;
using cheese_factory.Services.Auth;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDialogService _dialogService;
    private string _login = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public LoginViewModel(IAuthService authService, IDialogService dialogService)
    {
        _authService = authService;
        _dialogService = dialogService;
        Title = "Вход в систему";
        LoginCommand = new AsyncRelayCommand<string>(LoginAsync);
    }

    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public IAsyncRelayCommand<string> LoginCommand { get; }

    private async Task LoginAsync(string? password)
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(password))
        {
            ErrorMessage = "Введите логин и пароль.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            var result = await _authService.LoginAsync(Login, password);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? "Ошибка входа.";
                return;
            }

            _dialogService.ShowInfo($"Добро пожаловать, {result.Login}! Роль: {result.Role}");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
