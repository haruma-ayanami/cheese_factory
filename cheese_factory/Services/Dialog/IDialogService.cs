namespace cheese_factory.Services.Dialog;

public interface IDialogService
{
    void ShowInfo(string message, string title = "Информация");
    void ShowError(string message, string title = "Ошибка");
    bool Confirm(string message, string title = "Подтверждение");
}
