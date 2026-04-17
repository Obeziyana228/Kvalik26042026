using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class ReviewsView : UserControl
{
    private readonly IReviewService _reviewService;
    private readonly IServiceCatalogService _catalogService;
    private readonly MasterRepository _masterRepo;
    private readonly User? _currentUser;

    private List<Service> _services = new();
    private List<Master> _masters = new();
    private bool _isServiceMode = true;

    public ReviewsView(IReviewService reviewService, IServiceCatalogService catalogService,
        MasterRepository masterRepo, User? currentUser)
    {
        InitializeComponent();
        _reviewService = reviewService;
        _catalogService = catalogService;
        _masterRepo = masterRepo;
        _currentUser = currentUser;

        reviewTypeCombo.SelectedIndex = 0;
        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        var pagedServices = await _catalogService.GetServicesAsync(1, 100, null, true);
        _services = pagedServices.Items.ToList();

        _masters = (await _masterRepo.GetAllAsync()).ToList();

        UpdateTargetCombo();
        await LoadReviewsAsync();
    }

    private void UpdateTargetCombo()
    {
        if (_isServiceMode)
            targetCombo.ItemsSource = _services.Select(s => s.Name).ToList();
        else
            targetCombo.ItemsSource = _masters
                .Select(m => $"{m.User?.FirstName} {m.User?.LastName}".Trim())
                .ToList();

        if (targetCombo.ItemCount > 0)
            targetCombo.SelectedIndex = 0;
    }

    private async System.Threading.Tasks.Task LoadReviewsAsync()
    {
        int? serviceId = null;
        int? masterId = null;

        if (_isServiceMode && targetCombo.SelectedIndex >= 0 && targetCombo.SelectedIndex < _services.Count)
            serviceId = _services[targetCombo.SelectedIndex].Id;
        else if (!_isServiceMode && targetCombo.SelectedIndex >= 0 && targetCombo.SelectedIndex < _masters.Count)
            masterId = _masters[targetCombo.SelectedIndex].Id;

        var avg = await _reviewService.GetAverageRatingAsync(serviceId, masterId);
        avgRatingText.Text = avg > 0 ? $"Средняя оценка: {avg:F1} / 5" : "Отзывов пока нет";

        var reviews = serviceId.HasValue
            ? await _reviewService.GetReviewsAsync(serviceId, null)
            : await _reviewService.GetReviewsAsync(null, masterId);

        reviewsList.ItemsSource = reviews;
    }

    private void ReviewTypeCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _isServiceMode = reviewTypeCombo.SelectedIndex == 0;
        UpdateTargetCombo();
        _ = LoadReviewsAsync();
    }

    private async void SubmitButton_Click(object? sender, RoutedEventArgs e)
    {
        errorText.IsVisible = false;
        successText.IsVisible = false;

        if (_currentUser == null)
        {
            errorText.Text = "Необходимо войти в систему";
            errorText.IsVisible = true;
            return;
        }

        int? serviceId = null;
        int? masterId = null;

        if (_isServiceMode)
        {
            if (targetCombo.SelectedIndex < 0 || targetCombo.SelectedIndex >= _services.Count)
            {
                errorText.Text = "Выберите услугу";
                errorText.IsVisible = true;
                return;
            }
            serviceId = _services[targetCombo.SelectedIndex].Id;
        }
        else
        {
            if (targetCombo.SelectedIndex < 0 || targetCombo.SelectedIndex >= _masters.Count)
            {
                errorText.Text = "Выберите мастера";
                errorText.IsVisible = true;
                return;
            }
            masterId = _masters[targetCombo.SelectedIndex].Id;
        }

        var rating = (int)ratingSlider.Value;
        var comment = commentBox.Text?.Trim() ?? "";

        var result = await _reviewService.AddReviewAsync(_currentUser.Id, serviceId, masterId, rating, comment);
        if (!result.IsSuccess)
        {
            errorText.Text = result.ErrorMessage;
            errorText.IsVisible = true;
            return;
        }

        successText.Text = "Отзыв успешно отправлен!";
        successText.IsVisible = true;
        commentBox.Text = "";

        await LoadReviewsAsync();
    }
}
