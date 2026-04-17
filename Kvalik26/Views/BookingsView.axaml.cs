using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class BookingsView : UserControl
{
    private readonly IBookingService _bookingService;
    private readonly User? _currentUser;

    public BookingsView(IBookingService bookingService, User? currentUser)
    {
        InitializeComponent();
        _bookingService = bookingService;
        _currentUser = currentUser;

        LoadBookingsAsync();
    }

    private async void LoadBookingsAsync()
    {
        if (_currentUser == null) return;
        var bookings = await _bookingService.GetUserBookingsAsync(_currentUser.Id);
        bookingsList.ItemsSource = bookings;
    }

    private async void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not Booking booking) return;
        if (_currentUser == null) return;

        statusText.IsVisible = false;

        var result = await _bookingService.CancelBookingAsync(booking.Id, _currentUser.Id);
        if (!result.IsSuccess)
        {
            statusText.Foreground = Avalonia.Media.Brushes.Red;
            statusText.Text = result.ErrorMessage;
        }
        else
        {
            _currentUser.Balance += result.Value;  // обновляем локальный объект
            statusText.Foreground = Avalonia.Media.Brushes.Green;
            statusText.Text = $"Запись отменена. Возврат {result.Value} руб. на баланс. Новый баланс: {_currentUser.Balance} руб.";
        }

        statusText.IsVisible = true;
        LoadBookingsAsync();
    }
}
