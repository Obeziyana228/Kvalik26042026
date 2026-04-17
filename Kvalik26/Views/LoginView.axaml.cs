using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class LoginView : UserControl
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    public LoginView(IAuthService authService, INavigationService navigationService)
    {
        InitializeComponent();
        _authService = authService;
        _navigationService = navigationService;
    }

    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var login = loginBox.Text?.Trim() ?? "";
        var password = passwordBox.Text ?? "";

        errorText.IsVisible = false;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            errorText.Text = "Введите логин и пароль";
            errorText.IsVisible = true;
            return;
        }

        var user = await _authService.LoginAsync(login, password);
        if (user == null)
        {
            errorText.Text = "Неверный логин или пароль";
            errorText.IsVisible = true;
            return;
        }

        var roleName = user.Role?.Name ?? "";
        switch (roleName)
        {
            case "master":
                _navigationService.NavigateTo("MasterDashboard", user);
                break;
            case "moderator":
                _navigationService.NavigateTo("ModeratorDashboard", user);
                break;
            case "admin":
                _navigationService.NavigateTo("AdminDashboard", user);
                break;
            default:
                _navigationService.NavigateTo("Catalog", user);
                break;
        }
    }

    private void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo("Register");
    }
}
