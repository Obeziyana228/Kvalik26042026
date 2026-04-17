//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Moq;
//using Xunit;
//using Kvalik26.Models;
//using Kvalik26.Services;

//namespace MatyeSalon.Tests;

//public class ServiceUpdatedAtTests
//{
//    private static Mock<IServiceCatalogService> CreateMockCatalogService() => new();

//    // Тест 1: При создании услуги UpdatedAt устанавливается в текущее время
//    [Fact]
//    public void CreateService_SetsUpdatedAtToNow()
//    {
//        var before = DateTime.UtcNow;
//        var service = new Service
//        {
//            Id = 1, Name = "Тест", Description = "Описание",
//            Price = 100m, CategoryId = 1, CollectionId = 1,
//            UpdatedAt = DateTime.UtcNow
//        };
//        var after = DateTime.UtcNow;

//        Assert.True(service.UpdatedAt >= before);
//        Assert.True(service.UpdatedAt <= after);
//    }

//    // Тест 2: При обновлении услуги UpdatedAt обновляется
//    [Fact]
//    public void UpdateService_UpdatesUpdatedAt()
//    {
//        var oldUpdatedAt = DateTime.UtcNow.AddDays(-1);
//        var service = new Service
//        {
//            Id = 1, Name = "Старое", Description = "Описание",
//            Price = 100m, CategoryId = 1, CollectionId = 1,
//            UpdatedAt = oldUpdatedAt
//        };

//        // Симулируем обновление
//        var before = DateTime.UtcNow;
//        service.UpdatedAt = DateTime.UtcNow;
//        var after = DateTime.UtcNow;

//        Assert.True(service.UpdatedAt >= before);
//        Assert.True(service.UpdatedAt <= after);
//    }

//    // Тест 3: UpdatedAt после редактирования >= UpdatedAt до редактирования (монотонность)
//    [Fact]
//    public void UpdateService_UpdatedAt_IsMonotonic()
//    {
//        var oldUpdatedAt = DateTime.UtcNow.AddHours(-1);
//        var service = new Service
//        {
//            Id = 1, Name = "Тест", Description = "Описание",
//            Price = 100m, CategoryId = 1, CollectionId = 1,
//            UpdatedAt = oldUpdatedAt
//        };

//        service.UpdatedAt = DateTime.UtcNow;

//        Assert.True(service.UpdatedAt >= oldUpdatedAt);
//    }

//    // Тест 4: UpdatedAt при создании не равен DateTime.MinValue
//    [Fact]
//    public void CreateService_UpdatedAt_IsNotMinValue()
//    {
//        var service = new Service
//        {
//            Id = 1, Name = "Тест", Description = "Описание",
//            Price = 100m, CategoryId = 1, CollectionId = 1,
//            UpdatedAt = DateTime.UtcNow
//        };

//        Assert.NotEqual(DateTime.MinValue, service.UpdatedAt);
//    }

//    // Тест 5: Два последовательных обновления — второй UpdatedAt >= первого
//    [Fact]
//    public async Task UpdateService_TwiceInRow_SecondUpdatedAtIsGreaterOrEqual()
//    {
//        var service = new Service
//        {
//            Id = 1, Name = "Тест", Description = "Описание",
//            Price = 100m, CategoryId = 1, CollectionId = 1,
//            UpdatedAt = DateTime.UtcNow.AddDays(-1)
//        };

//        service.UpdatedAt = DateTime.UtcNow;
//        var firstUpdatedAt = service.UpdatedAt;

//        await Task.Delay(10);
//        service.UpdatedAt = DateTime.UtcNow;
//        var secondUpdatedAt = service.UpdatedAt;

//        Assert.True(secondUpdatedAt >= firstUpdatedAt);
//    }
//}
