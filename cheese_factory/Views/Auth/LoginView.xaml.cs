using System.Windows;
using System.Windows.Controls;
using cheese_factory.ViewModels;

namespace cheese_factory.Views.Auth;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel)
        {
            await viewModel.LoginCommand.ExecuteAsync(PasswordInput.Password);
        }
    }
}
