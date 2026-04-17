using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class ServiceRepository : IRepository<Service>
{
    private readonly AppDbContextFactory _factory;

    public ServiceRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.Services
            .Include(s => s.Collection).Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Service>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.Services
            .Include(s => s.Collection).Include(s => s.Category)
            .ToListAsync();
    }

    public async Task<Service> AddAsync(Service entity)
    {
        using var db = _factory.Create();
        db.Services.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Service entity)
    {
        using var db = _factory.Create();
        db.Services.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var service = await db.Services.FindAsync(id);
        if (service != null)
        {
            db.Services.Remove(service);
            await db.SaveChangesAsync();
        }
    }

    public async Task<PagedResult<Service>> GetPagedAsync(int page, int pageSize, int? collectionId, bool sortAlpha)
    {
        using var db = _factory.Create();
        var query = db.Services
            .Include(s => s.Collection).Include(s => s.Category)
            .AsQueryable();

        if (collectionId.HasValue)
            query = query.Where(s => s.CollectionId == collectionId.Value);

        if (sortAlpha)
            query = query.OrderBy(s => s.Name);

        var totalCount = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<Service>(items, totalCount, page, pageSize);
    }
}
