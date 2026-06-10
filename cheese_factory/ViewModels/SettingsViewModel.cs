using CommunityToolkit.Mvvm.Input;
using cheese_factory.Services.Database;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly IDatabaseConnectionService _databaseConnectionService;
    private readonly IDialogService _dialogService;
    private string _connectionStatus = "Не проверено";

    public SettingsViewModel(IDatabaseConnectionService databaseConnectionService, IDialogService dialogService)
    {
        _databaseConnectionService = databaseConnectionService;
        _dialogService = dialogService;
        Title = "Настройки";
        CheckConnectionCommand = new AsyncRelayCommand(CheckConnectionAsync);
    }

    public string ConnectionStatus
    {
        get => _connectionStatus;
        set => SetProperty(ref _connectionStatus, value);
    }

    public IAsyncRelayCommand CheckConnectionCommand { get; }

    private async Task CheckConnectionAsync()
    {
        try
        {
            var canConnect = await _databaseConnectionService.CanConnectAsync();
            ConnectionStatus = canConnect ? "Подключение успешно" : "Нет подключения";
        }
        catch (Exception ex)
        {
            ConnectionStatus = "Ошибка подключения";
            _dialogService.ShowError(ex.Message);
        }
    }
}
