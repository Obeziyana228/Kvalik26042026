using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class BookingView : UserControl
{
    private readonly IBookingService _bookingService;
    private readonly INavigationService _navigationService;
    private readonly Service _service;
    private readonly User? _currentUser;
    private readonly MasterServiceRepository _masterServiceRepo;

    private List<Master> _masters = new();

    public BookingView(IBookingService bookingService, INavigationService navigationService,
        MasterServiceRepository masterServiceRepo, Service service, User? currentUser)
    {
        InitializeComponent();
        _bookingService = bookingService;
        _navigationService = navigationService;
        _masterServiceRepo = masterServiceRepo;
        _service = service;
        _currentUser = currentUser;

        serviceNameText.Text = _service.Name;
        servicePriceText.Text = $"Цена: {_service.Price} руб.";
        balanceText.Text = $"Ваш баланс: {_currentUser?.Balance ?? 0} руб.";

        LoadMastersAsync();
    }

    private async void LoadMastersAsync()
    {
        var masterServices = await _masterServiceRepo.GetAllAsync();
        _masters = masterServices
            .Where(ms => ms.ServiceId == _service.Id && ms.Master != null)
            .Select(ms => ms.Master!)
            .ToList();

        masterCombo.ItemsSource = _masters
            .Select(m => $"{m.User?.FirstName} {m.User?.LastName}".Trim())
            .ToList();

        if (_masters.Count > 0)
            masterCombo.SelectedIndex = 0;
    }

    private void MasterCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e) { }

    private async void ConfirmButton_Click(object? sender, RoutedEventArgs e)
    {
        errorText.IsVisible = false;
        successText.IsVisible = false;

        if (_currentUser == null)
        {
            errorText.Text = "Необходимо войти в систему";
            errorText.IsVisible = true;
            return;
        }

        if (masterCombo.SelectedIndex < 0 || masterCombo.SelectedIndex >= _masters.Count)
        {
            errorText.Text = "Выберите мастера";
            errorText.IsVisible = true;
            return;
        }

        if (datePicker.SelectedDate == null)
        {
            errorText.Text = "Выберите дату";
            errorText.IsVisible = true;
            return;
        }

        if (!TimeSpan.TryParse(timeBox.Text, out var time))
        {
            errorText.Text = "Введите время в формате ЧЧ:ММ";
            errorText.IsVisible = true;
            return;
        }

        // Проверка формата ЧЧ:ММ и допустимых значений
        var timeParts = timeBox.Text?.Split(':');
        if (timeParts == null || timeParts.Length != 2
            || !int.TryParse(timeParts[0], out var hours)
            || !int.TryParse(timeParts[1], out var minutes)
            || hours < 0 || hours > 23
            || minutes < 0 || minutes > 59)
        {
            errorText.Text = "Введите корректное время в формате ЧЧ:ММ (например 14:30)";
            errorText.IsVisible = true;
            return;
        }

        var selectedMaster = _masters[masterCombo.SelectedIndex];
        var scheduledAt = DateTime.SpecifyKind(datePicker.SelectedDate.Value.Date + time, DateTimeKind.Utc);

        var result = await _bookingService.CreateBookingAsync(
            _currentUser.Id, _service.Id, selectedMaster.Id, scheduledAt);

        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        successText.Text = $"Запись создана! Номер в очереди будет присвоен.";
        successText.IsVisible = true;
        confirmButton.IsEnabled = false;
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo("Catalog", _currentUser);
    }
}
