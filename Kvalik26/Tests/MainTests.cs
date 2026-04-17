using System;
using System.Threading.Tasks;
using Xunit;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Repositories;
using Kvalik26.Services;
using MatyeSalon.Tests.Helpers;

namespace MatyeSalon.Tests;

public class MainTests
{
    // ── Auth ──────────────────────────────────────────────────────────────

    // Неверный пароль — LoginAsync должен вернуть null
    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new AuthService(new UserRepository(factory));
        await svc.RegisterAsync("Иван", "Иванов", "ivan", "password123");

        var user = await svc.LoginAsync("ivan", "wrongpass");

        Assert.Null(user);
    }

    // Пустой логин — регистрация должна вернуть ошибку
    [Fact]
    public async Task Register_EmptyLogin_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new AuthService(new UserRepository(factory));

        var result = await svc.RegisterAsync("Анна", "Петрова", "", "secure123");

        Assert.False(result.IsSuccess);
        Assert.Contains("Логин", result.ErrorMessage);
    }

    // Пароль короче 6 символов — регистрация должна вернуть ошибку
    [Fact]
    public async Task Register_ShortPassword_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new AuthService(new UserRepository(factory));

        var result = await svc.RegisterAsync("Анна", "Петрова", "anna", "123");

        Assert.False(result.IsSuccess);
        Assert.Contains("6", result.ErrorMessage);
    }

    // ── Balance ───────────────────────────────────────────────────────────

    // Сумма пополнения 0 — должна вернуться ошибка
    [Fact]
    public async Task TopUp_ZeroAmount_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new BalanceService(new UserRepository(factory));
        var user = await new UserRepository(factory).AddAsync(new User
        {
            RoleId = 1, FirstName = "Т", LastName = "Т", Login = "u1",
            PasswordHash = "h", Balance = 0m, CreatedAt = DateTime.UtcNow
        });

        var result = await svc.TopUpAsync(user.Id, 0m, "1234567890123456", "12/27", "123");

        Assert.False(result.IsSuccess);
        Assert.Contains("больше нуля", result.ErrorMessage);
    }

    // Отрицательная сумма — должна вернуться ошибка
    [Fact]
    public async Task TopUp_NegativeAmount_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new BalanceService(new UserRepository(factory));
        var user = await new UserRepository(factory).AddAsync(new User
        {
            RoleId = 1, FirstName = "Т", LastName = "Т", Login = "u2",
            PasswordHash = "h", Balance = 0m, CreatedAt = DateTime.UtcNow
        });

        var result = await svc.TopUpAsync(user.Id, -50m, "1234567890123456", "12/27", "123");

        Assert.False(result.IsSuccess);
    }

    // Номер карты не 16 цифр — должна вернуться ошибка
    [Fact]
    public async Task TopUp_InvalidCardNumber_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new BalanceService(new UserRepository(factory));
        var user = await new UserRepository(factory).AddAsync(new User
        {
            RoleId = 1, FirstName = "Т", LastName = "Т", Login = "u3",
            PasswordHash = "h", Balance = 0m, CreatedAt = DateTime.UtcNow
        });

        var result = await svc.TopUpAsync(user.Id, 100m, "1234", "12/27", "123");

        Assert.False(result.IsSuccess);
        Assert.Contains("карты", result.ErrorMessage);
    }

    // Пользователь не существует — пополнение должно вернуть ошибку
    [Fact]
    public async Task TopUp_NonExistentUser_ReturnsFail()
    {
        var factory = TestDbFactory.Create(Guid.NewGuid().ToString());
        var svc = new BalanceService(new UserRepository(factory));

        var result = await svc.TopUpAsync(9999, 100m, "1234567890123456", "12/27", "123");

        Assert.False(result.IsSuccess);
        Assert.Contains("не найден", result.ErrorMessage);
    }

    // ── Review ────────────────────────────────────────────────────────────

    // Оценка 0 — ниже допустимого минимума, должна вернуться ошибка
    [Fact]
    public async Task AddReview_RatingTooLow_ReturnsFail()
    {
        var dbName = Guid.NewGuid().ToString();
        var factory = TestDbFactory.Create(dbName);
        var db = factory.Create();
        var svc = new ReviewService(new ReviewRepository(db), new BookingRepository(factory));

        var result = await svc.AddReviewAsync(1, 1, null, 0, "Плохо");

        Assert.False(result.IsSuccess);
        Assert.Contains("1 до 5", result.ErrorMessage);
    }

    // Оценка 6 — выше допустимого максимума, должна вернуться ошибка
    [Fact]
    public async Task AddReview_RatingTooHigh_ReturnsFail()
    {
        var dbName = Guid.NewGuid().ToString();
        var factory = TestDbFactory.Create(dbName);
        var db = factory.Create();
        var svc = new ReviewService(new ReviewRepository(db), new BookingRepository(factory));

        var result = await svc.AddReviewAsync(1, 1, null, 6, "Супер");

        Assert.False(result.IsSuccess);
        Assert.Contains("1 до 5", result.ErrorMessage);
    }

    // Нет записи на услугу — отзыв оставить нельзя
    [Fact]
    public async Task AddReview_NoBooking_ReturnsFail()
    {
        var dbName = Guid.NewGuid().ToString();
        var factory = TestDbFactory.Create(dbName);
        var db = factory.Create();
        var svc = new ReviewService(new ReviewRepository(db), new BookingRepository(factory));

        var result = await svc.AddReviewAsync(999, 1, null, 4, "Хорошо");

        Assert.False(result.IsSuccess);
        Assert.Contains("записи", result.ErrorMessage);
    }

    // ── Booking ───────────────────────────────────────────────────────────

    // Несуществующий пользователь — создание записи должно вернуть ошибку
    [Fact]
    public async Task CreateBooking_UserNotFound_ReturnsFail()
    {
        var dbName = Guid.NewGuid().ToString();
        var factory = TestDbFactory.Create(dbName);
        var db = factory.Create();
        var svc = new BookingService(
            new BookingRepository(factory),
            new QueueRepository(db),
            new UserRepository(factory),
            new ServiceRepository(factory));

        var result = await svc.CreateBookingAsync(9999, 1, 1, DateTime.UtcNow.AddDays(1));

        Assert.False(result.IsSuccess);
        Assert.Contains("Пользователь", result.ErrorMessage);
    }
}
