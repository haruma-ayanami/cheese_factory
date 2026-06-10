using System.Windows;
using cheese_factory.ViewModels;

namespace cheese_factory;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
