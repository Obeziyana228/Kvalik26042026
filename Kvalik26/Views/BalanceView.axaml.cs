using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class BalanceView : UserControl
{
    private readonly IBalanceService _balanceService;
    private readonly User? _currentUser;

    public BalanceView(IBalanceService balanceService, User? currentUser)
    {
        InitializeComponent();
        _balanceService = balanceService;
        _currentUser = currentUser;

        LoadBalanceAsync();
    }

    private async void LoadBalanceAsync()
    {
        if (_currentUser == null) return;
        var balance = await _balanceService.GetBalanceAsync(_currentUser.Id);
        _currentUser.Balance = balance;
        balanceText.Text = $"Ваш баланс: {balance} руб.";
    }

    private async void TopUpButton_Click(object? sender, RoutedEventArgs e)
    {
        errorText.IsVisible = false;
        successText.IsVisible = false;

        if (_currentUser == null)
        {
            errorText.Text = "Необходимо войти в систему";
            errorText.IsVisible = true;
            return;
        }

        if (!decimal.TryParse(amountBox.Text, out var amount))
        {
            errorText.Text = "Введите корректную сумму";
            errorText.IsVisible = true;
            return;
        }

        var cardNumber = cardNumberBox.Text?.Trim() ?? "";
        var expiry = expiryBox.Text?.Trim() ?? "";
        var cvv = cvvBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
        {
            errorText.Text = "Некорректный номер карты (16 цифр)";
            errorText.IsVisible = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(expiry) || !System.Text.RegularExpressions.Regex.IsMatch(expiry, @"^\d{2}/\d{2}$"))
        {
            errorText.Text = "Введите срок карты в формате ММ/ГГ";
            errorText.IsVisible = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(cvv) || cvv.Length != 3 || !cvv.All(char.IsDigit))
        {
            errorText.Text = "CVV должен содержать 3 цифры";
            errorText.IsVisible = true;
            return;
        }

        var result = await _balanceService.TopUpAsync(_currentUser.Id, amount, cardNumber, expiry, cvv);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        _currentUser.Balance = result.Value;
        balanceText.Text = $"Ваш баланс: {result.Value} руб.";
        successText.Text = $"Баланс успешно пополнен на {amount} руб.";
        successText.IsVisible = true;

        amountBox.Text = "";
        cardNumberBox.Text = "";
        expiryBox.Text = "";
        cvvBox.Text = "";
    }
}
