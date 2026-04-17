using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;

namespace MatyeSalon.Tests.Helpers;

public static class TestDbFactory
{
    public static AppDbContextFactory Create(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContextFactory(options);
    }

    public static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }
}
