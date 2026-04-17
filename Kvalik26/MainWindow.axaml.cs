using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;
using Kvalik26.Views;

namespace Kvalik26
{
    public partial class MainWindow : Window
    {
        private User? _currentUser;

        // Services (created manually, no DI container)
        private readonly AppDbContext _db;
        private readonly AuthService _authService;
        private readonly BalanceService _balanceService;
        private readonly BookingService _bookingService;
        private readonly ServiceCatalogService _catalogService;
        private readonly ReviewService _reviewService;
        private readonly QualificationService _qualificationService;
        private readonly NavigationService _navigationService;

        // Repositories
        private readonly UserRepository _userRepo;
        private readonly ServiceRepository _serviceRepo;
        private readonly BookingRepository _bookingRepo;
        private readonly QueueRepository _queueRepo;
        private readonly ReviewRepository _reviewRepo;
        private readonly MasterRepository _masterRepo;
        private readonly MasterServiceRepository _masterServiceRepo;
        private readonly QualificationRequestRepository _requestRepo;

        public MainWindow()
        {
            InitializeComponent();

            // Build DbContext
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql("Host=localhost;Port=5432;Database=Matie;Username=postgres;Password=9154")
                .Options;
            _db = new AppDbContext(options);
            var dbFactory = new AppDbContextFactory(options);

            // Repositories
            _userRepo = new UserRepository(dbFactory);
            _serviceRepo = new ServiceRepository(dbFactory);
            _bookingRepo = new BookingRepository(dbFactory);
            _queueRepo = new QueueRepository(_db);
            _reviewRepo = new ReviewRepository(_db);
            _masterRepo = new MasterRepository(dbFactory);
            _masterServiceRepo = new MasterServiceRepository(dbFactory);
            _requestRepo = new QualificationRequestRepository(dbFactory);

            // Services
            _authService = new AuthService(_userRepo);
            _balanceService = new BalanceService(_userRepo);
            _bookingService = new BookingService(_bookingRepo, _queueRepo, _userRepo, _serviceRepo);
            _catalogService = new ServiceCatalogService(_serviceRepo);
            _reviewService = new ReviewService(_reviewRepo, _bookingRepo);
            _qualificationService = new QualificationService(_requestRepo, _masterRepo, dbFactory);
            _navigationService = new NavigationService(this);

            // Load collections for right panel combo
            LoadCollectionsAsync();
            LoadLogoAsync();

            // Start at Login
            NavigateTo("Login");
        }

        private void LoadLogoAsync()
        {
            try
            {
                var logo = new Avalonia.Controls.Image
                {
                    Source = new Avalonia.Media.Imaging.Bitmap(
                        Avalonia.Platform.AssetLoader.Open(
                            new Uri("avares://Kvalik26/Assets/Images/Logo.png"))),
                    Stretch = Avalonia.Media.Stretch.Uniform
                };
                logoBorder.Child = logo;
            }
            catch
            {
                // Логотип не найден — оставляем текст
            }
        }

        private async void LoadCollectionsAsync()
        {
            var collections = await _db.Collections.ToListAsync();
            var items = collections.Select(c => c.Name).ToList();
            items.Insert(0, "Все коллекции");
            collectionsCombo.ItemsSource = items;
            collectionsCombo.SelectedIndex = 0;
        }

        public void NavigateTo(string viewName, object? parameter = null)
        {
            UserControl? view = viewName switch
            {
                "Login" => new LoginView(_authService, _navigationService),
                "Register" => new RegisterView(_authService, _navigationService),
                "Catalog" => CreateCatalogView(parameter),
                "Booking" => CreateBookingView(parameter),
                "Bookings" => CreateBookingsView(parameter),
                "Balance" => CreateBalanceView(parameter),
                "Reviews" => CreateReviewsView(parameter),
                "MasterDashboard" => CreateMasterDashboardView(parameter),
                "ModeratorDashboard" => CreateModeratorDashboardView(parameter),
                "AdminDashboard" => CreateAdminDashboardView(parameter),
                _ => null
            };

            if (view != null)
            {
                contentArea.Content = view;

                // Update current user if passed
                if (parameter is User u)
                    _currentUser = u;

                UpdateNavPanel();
            }
        }

        private CatalogView CreateCatalogView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new CatalogView(_catalogService, _bookingService, _navigationService, _currentUser);
        }

        private BookingView? CreateBookingView(object? parameter)
        {
            if (parameter is ValueTuple<Service, User?> tuple)
            {
                var (service, user) = tuple;
                if (user != null) _currentUser = user;
                return new BookingView(_bookingService, _navigationService, _masterServiceRepo, service, _currentUser);
            }
            return null;
        }

        private BookingsView CreateBookingsView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new BookingsView(_bookingService, _currentUser);
        }

        private BalanceView CreateBalanceView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new BalanceView(_balanceService, _currentUser);
        }

        private ReviewsView CreateReviewsView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new ReviewsView(_reviewService, _catalogService, _masterRepo, _currentUser);
        }

        private MasterDashboardView CreateMasterDashboardView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new MasterDashboardView(_bookingService, _qualificationService, _reviewService, _masterRepo, _currentUser);
        }

        private ModeratorDashboardView CreateModeratorDashboardView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new ModeratorDashboardView(_catalogService, _qualificationService,
                _masterRepo, _masterServiceRepo, _requestRepo);
        }

        private AdminDashboardView CreateAdminDashboardView(object? parameter)
        {
            if (parameter is User u) _currentUser = u;
            return new AdminDashboardView(_authService, _userRepo, _masterRepo);
        }

        private void UpdateNavPanel()
        {
            navPanel.Children.Clear();

            var roleName = _currentUser?.Role?.Name ?? "";

            switch (roleName)
            {
                case "user":
                    AddNavButton("Услуги", () => NavigateTo("Catalog", _currentUser));
                    AddNavButton("Мои записи", () => NavigateTo("Bookings", _currentUser));
                    AddNavButton("Баланс", () => NavigateTo("Balance", _currentUser));
                    AddNavButton("Отзывы", () => NavigateTo("Reviews", _currentUser));
                    AddNavButton("Выход", Logout);
                    break;
                case "master":
                    AddNavButton("Мои записи", () => NavigateTo("MasterDashboard", _currentUser));
                    AddNavButton("Выход", Logout);
                    break;
                case "moderator":
                    AddNavButton("Управление", () => NavigateTo("ModeratorDashboard", _currentUser));
                    AddNavButton("Выход", Logout);
                    break;
                case "admin":
                    AddNavButton("Администрирование", () => NavigateTo("AdminDashboard", _currentUser));
                    AddNavButton("Выход", Logout);
                    break;
                default:
                    // Not logged in — no nav buttons
                    break;
            }
        }

        private void AddNavButton(string text, Action onClick)
        {
            var btn = new Button
            {
                Content = text,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
                FontSize = 12,
                Padding = new Thickness(8, 6),
                Background = Avalonia.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };
            btn.Click += (_, _) => onClick();
            navPanel.Children.Add(btn);
        }

        private void Logout()
        {
            _currentUser = null;
            UpdateNavPanel();
            NavigateTo("Login");
        }

        // Title bar drag
        private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
                BeginMoveDrag(e);
        }

        private void MinimizeButton_Click(object? sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private async void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            var dialog = new Views.ConfirmationDialog();
            await dialog.ShowDialog(this);
            if (dialog.Result)
                Close();
        }

        private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (contentArea.Content is CatalogView catalog)
                catalog.SetSearch(searchBox.Text ?? "");
        }

        private void CollectionsCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            // Collection filter — can be extended
        }

        private void PrevPageButton_Click(object? sender, RoutedEventArgs e)
        {
            if (contentArea.Content is CatalogView catalog)
                catalog.GoToPage(Math.Max(1, GetCurrentPage(catalog) - 1));
        }

        private void NextPageButton_Click(object? sender, RoutedEventArgs e)
        {
            if (contentArea.Content is CatalogView catalog)
                catalog.GoToPage(GetCurrentPage(catalog) + 1);
        }

        private static int GetCurrentPage(CatalogView catalog) => catalog._currentPage;
    }
}
