using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class CatalogView : UserControl
{
    private readonly IServiceCatalogService _catalogService;
    private readonly IBookingService _bookingService;
    private readonly INavigationService _navigationService;
    private readonly User? _currentUser;

    public int _currentPage = 1;
    private const int PageSize = 10;
    private int? _categoryFilter = null; // 1=Кастом, 2=Косплей, 3=Праздники
    private string _searchQuery = "";

    public CatalogView(IServiceCatalogService catalogService, IBookingService bookingService,
        INavigationService navigationService, User? currentUser)
    {
        InitializeComponent();
        _catalogService = catalogService;
        _bookingService = bookingService;
        _navigationService = navigationService;
        _currentUser = currentUser;

        LoadServicesAsync();
    }

    public void SetSearch(string query)
    {
        _searchQuery = query?.Trim() ?? "";
        _currentPage = 1;
        LoadServicesAsync();
    }

    private async void LoadServicesAsync()
    {
        var result = await _catalogService.GetServicesAsync(_currentPage, PageSize, null, true);

        IEnumerable<Service> items = result.Items;

        // Фильтр по категории
        if (_categoryFilter.HasValue)
            items = items.Where(s => s.CategoryId == _categoryFilter.Value);

        // Поиск по названию
        if (!string.IsNullOrWhiteSpace(_searchQuery))
            items = items.Where(s => s.Name.Contains(_searchQuery, System.StringComparison.OrdinalIgnoreCase));

        var list = items.Select(s => new ServiceCard(s)).ToList();
        servicesList.ItemsSource = list;

        var from = list.Count > 0 ? (_currentPage - 1) * PageSize + 1 : 0;
        var to = from + list.Count - 1;
        paginationText.Text = $"{from}-{to} из {result.TotalCount}";
    }

    private void CustomButton_Click(object? sender, RoutedEventArgs e)
    {
        _categoryFilter = 1;
        _currentPage = 1;
        LoadServicesAsync();
    }

    private void CosplayButton_Click(object? sender, RoutedEventArgs e)
    {
        _categoryFilter = 2;
        _currentPage = 1;
        LoadServicesAsync();
    }

    private void HolidayButton_Click(object? sender, RoutedEventArgs e)
    {
        _categoryFilter = 3;
        _currentPage = 1;
        LoadServicesAsync();
    }

    private void AllButton_Click(object? sender, RoutedEventArgs e)
    {
        _categoryFilter = null;
        _currentPage = 1;
        LoadServicesAsync();
    }

    private void BookButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Service service)
            _navigationService.NavigateTo("Booking", (service, _currentUser));
    }

    public void GoToPage(int page)
    {
        _currentPage = page;
        LoadServicesAsync();
    }
}
