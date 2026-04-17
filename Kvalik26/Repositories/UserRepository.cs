using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class UserRepository : IRepository<User>
{
    private readonly AppDbContextFactory _factory;

    public UserRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.Users.Include(u => u.Role).ToListAsync();
    }

    public async Task<User> AddAsync(User entity)
    {
        using var db = _factory.Create();
        db.Users.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(User entity)
    {
        using var db = _factory.Create();
        db.Users.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var user = await db.Users.FindAsync(id);
        if (user != null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync();
        }
    }

    public async Task<User?> FindByLoginAsync(string login)
    {
        using var db = _factory.Create();
        return await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login == login);
    }
}
