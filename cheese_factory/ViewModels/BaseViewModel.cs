using CommunityToolkit.Mvvm.ComponentModel;

namespace cheese_factory.ViewModels;

public abstract class BaseViewModel : ObservableObject
{
    private string _title = string.Empty;

    public string Title
    {
        get => _title;
        protected set => SetProperty(ref _title, value);
    }
}
