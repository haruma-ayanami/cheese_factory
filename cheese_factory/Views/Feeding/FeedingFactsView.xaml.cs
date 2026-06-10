using System.Windows;
using System.Windows.Controls;
using cheese_factory.ViewModels;

namespace cheese_factory.Views.Feeding;

public partial class FeedingFactsView : UserControl
{
    public FeedingFactsView()
    {
        InitializeComponent();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ILoadableViewModel loadable)
        {
            await loadable.LoadAsync();
        }
    }
}
