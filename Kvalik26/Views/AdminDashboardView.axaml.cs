using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;

namespace Kvalik26.Views;

public partial class AdminDashboardView : UserControl
{
    private readonly IAuthService _authService;
    private readonly UserRepository _userRepo;
    private readonly MasterRepository _masterRepo;

    private List<User> _users = new();
    private User? _editingUser = null;

    private static readonly Dictionary<string, int> RoleIds = new()
    {
        { "user", 1 },
        { "master", 2 },
        { "moderator", 3 },
        { "admin", 4 }
    };

    public AdminDashboardView(IAuthService authService, UserRepository userRepo, MasterRepository masterRepo)
    {
        InitializeComponent();
        _authService = authService;
        _userRepo = userRepo;
        _masterRepo = masterRepo;

        staffRoleCombo.SelectedIndex = 0;
        LoadUsersAsync();
    }

    private async void LoadUsersAsync()
    {
        _users = (await _userRepo.GetAllAsync()).ToList();
        usersList.ItemsSource = _users;
    }

    private void UsersList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (usersList.SelectedItem is User u)
        {
            _editingUser = u;
            editFirstNameBox.Text = u.FirstName;
            editLastNameBox.Text = u.LastName;
            editLoginBox.Text = u.Login;
        }
    }

    private async void DeleteUserButton_Click(object? sender, RoutedEventArgs e)
    {
        userErrorText.IsVisible = false;
        userSuccessText.IsVisible = false;

        if (usersList.SelectedItem is not User u)
        {
            userErrorText.Text = "Выберите пользователя для удаления";
            userErrorText.IsVisible = true;
            return;
        }

        await _userRepo.DeleteAsync(u.Id);
        userSuccessText.Text = $"Пользователь {u.FirstName} {u.LastName} удалён";
        userSuccessText.IsVisible = true;
        _editingUser = null;
        editFirstNameBox.Text = "";
        editLastNameBox.Text = "";
        editLoginBox.Text = "";
        LoadUsersAsync();
    }

    private void EditUserButton_Click(object? sender, RoutedEventArgs e)
    {
        if (usersList.SelectedItem is User u)
        {
            _editingUser = u;
            editFirstNameBox.Text = u.FirstName;
            editLastNameBox.Text = u.LastName;
            editLoginBox.Text = u.Login;
        }
    }

    private async void SaveUserButton_Click(object? sender, RoutedEventArgs e)
    {
        userErrorText.IsVisible = false;
        userSuccessText.IsVisible = false;

        if (_editingUser == null)
        {
            userErrorText.Text = "Выберите пользователя";
            userErrorText.IsVisible = true;
            return;
        }

        var firstName = editFirstNameBox.Text?.Trim() ?? "";
        var lastName = editLastNameBox.Text?.Trim() ?? "";
        var login = editLoginBox.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(login))
        {
            userErrorText.Text = "Заполните все поля";
            userErrorText.IsVisible = true;
            return;
        }

        _editingUser.FirstName = firstName;
        _editingUser.LastName = lastName;
        _editingUser.Login = login;

        await _userRepo.UpdateAsync(_editingUser);

        userSuccessText.Text = "Данные пользователя обновлены";
        userSuccessText.IsVisible = true;
        LoadUsersAsync();
    }

    private async void AddStaffButton_Click(object? sender, RoutedEventArgs e)
    {
        staffErrorText.IsVisible = false;
        staffSuccessText.IsVisible = false;

        var firstName = staffFirstNameBox.Text?.Trim() ?? "";
        var lastName = staffLastNameBox.Text?.Trim() ?? "";
        var login = staffLoginBox.Text?.Trim() ?? "";
        var password = staffPasswordBox.Text ?? "";
        var roleName = (staffRoleCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "master";

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            staffErrorText.Text = "Введите имя и фамилию";
            staffErrorText.IsVisible = true;
            return;
        }

        if (password.Length < 6)
        {
            staffErrorText.Text = "Пароль должен содержать минимум 6 символов";
            staffErrorText.IsVisible = true;
            return;
        }

        var result = await _authService.RegisterAsync(firstName, lastName, login, password);
        if (!result.IsSuccess)
        {
            staffErrorText.Text = result.ErrorMessage;
            staffErrorText.IsVisible = true;
            return;
        }

        // Update role to the selected staff role
        if (RoleIds.TryGetValue(roleName, out var roleId))
        {
            result.Value!.RoleId = roleId;
            await _userRepo.UpdateAsync(result.Value);
        }

        // Если роль master — создаём запись в таблице Masters
        if (roleName == "master" && result.Value != null)
        {
            var master = new Master
            {
                UserId = result.Value.Id,
                QualificationId = 1 // Стажёр lv1 по умолчанию
            };
            await _masterRepo.AddAsync(master);
        }

        staffSuccessText.Text = $"Сотрудник {firstName} {lastName} добавлен с ролью {roleName}";
        staffSuccessText.IsVisible = true;

        staffFirstNameBox.Text = "";
        staffLastNameBox.Text = "";
        staffLoginBox.Text = "";
        staffPasswordBox.Text = "";
        staffRoleCombo.SelectedIndex = 0;

        LoadUsersAsync();
    }
}
