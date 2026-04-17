using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class RegisterView : UserControl
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    public RegisterView(IAuthService authService, INavigationService navigationService)
    {
        InitializeComponent();
        _authService = authService;
        _navigationService = navigationService;
    }

    private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        var firstName = firstNameBox.Text?.Trim() ?? "";
        var lastName = lastNameBox.Text?.Trim() ?? "";
        var login = loginBox.Text?.Trim() ?? "";
        var password = passwordBox.Text ?? "";
        var confirmPassword = confirmPasswordBox.Text ?? "";

        errorText.IsVisible = false;

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            errorText.Text = "Введите имя и фамилию";
            errorText.IsVisible = true;
            return;
        }

        if (password != confirmPassword)
        {
            errorText.Text = "Пароли не совпадают";
            errorText.IsVisible = true;
            return;
        }

        if (password.Length < 6)
        {
            errorText.Text = "Пароль должен содержать минимум 6 символов";
            errorText.IsVisible = true;
            return;
        }

        var result = await _authService.RegisterAsync(firstName, lastName, login, password);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        _navigationService.NavigateTo("Login");
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo("Login");
    }
}
