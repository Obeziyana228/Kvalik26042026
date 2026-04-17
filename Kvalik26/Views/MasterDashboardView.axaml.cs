using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class MasterDashboardView : UserControl
{
    private readonly IBookingService _bookingService;
    private readonly IQualificationService _qualificationService;
    private readonly IReviewService _reviewService;
    private readonly MasterRepository _masterRepo;
    private readonly User? _currentUser;

    private Master? _master;

    public MasterDashboardView(IBookingService bookingService, IQualificationService qualificationService,
        IReviewService reviewService, MasterRepository masterRepo, User? currentUser)
    {
        InitializeComponent();
        _bookingService = bookingService;
        _qualificationService = qualificationService;
        _reviewService = reviewService;
        _masterRepo = masterRepo;
        _currentUser = currentUser;

        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        if (_currentUser == null) return;

        _master = await _masterRepo.GetByUserIdAsync(_currentUser.Id);
        if (_master == null) return;

        qualificationText.Text = $"Квалификация: {_master.Qualification?.Title ?? "—"}";

        // Записи
        var bookings = await _bookingService.GetMasterBookingsAsync(_master.Id);
        bookingsList.ItemsSource = bookings;

        // Отзывы
        var reviews = await _reviewService.GetReviewsAsync(null, _master.Id);
        masterReviewsList.ItemsSource = reviews;

        var avg = await _reviewService.GetAverageRatingAsync(null, _master.Id);
        masterAvgRatingText.Text = avg > 0
            ? $"Средняя оценка: {avg:F1} / 5"
            : "Отзывов пока нет";
    }

    private async void CompleteBookingButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not Booking booking) return;
        if (_master == null) return;

        errorText.IsVisible = false;

        var result = await _bookingService.CompleteBookingAsync(booking.Id, _master.Id);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        requestStatusText.Text = "Услуга завершена.";
        LoadDataAsync();
    }

    private async void CancelBookingButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not Booking booking) return;
        if (_master == null) return;

        errorText.IsVisible = false;

        var result = await _bookingService.CancelBookingByMasterAsync(booking.Id, _master.Id);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        requestStatusText.Text = $"Запись отменена. Клиенту возвращено {result.Value} руб.";
        LoadDataAsync();
    }

    private async void SubmitRequestButton_Click(object? sender, RoutedEventArgs e)
    {
        errorText.IsVisible = false;

        if (_master == null)
        {
            errorText.Text = "Профиль мастера не найден";
            errorText.IsVisible = true;
            return;
        }

        var result = await _qualificationService.SubmitRequestAsync(_master.Id);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        requestStatusText.Text = "Заявка подана, ожидайте рассмотрения";
        submitRequestButton.IsEnabled = false;
    }
}
