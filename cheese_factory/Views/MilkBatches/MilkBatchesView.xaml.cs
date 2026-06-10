using System.Windows;
using System.Windows.Controls;
using cheese_factory.ViewModels;

namespace cheese_factory.Views.MilkBatches;

public partial class MilkBatchesView : UserControl
{
    public MilkBatchesView()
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
