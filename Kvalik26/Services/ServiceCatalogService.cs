using System;
using System.Threading.Tasks;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class ServiceCatalogService : IServiceCatalogService
{
    private readonly ServiceRepository _serviceRepo;

    public ServiceCatalogService(ServiceRepository serviceRepo)
    {
        _serviceRepo = serviceRepo;
    }

    public async Task<PagedResult<Service>> GetServicesAsync(int page, int pageSize, int? collectionId, bool sortAlpha)
        => await _serviceRepo.GetPagedAsync(page, pageSize, collectionId, sortAlpha);

    public async Task<Service> CreateServiceAsync(CreateServiceDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            CollectionId = dto.CollectionId,
            UpdatedAt = DateTime.UtcNow
        };
        return await _serviceRepo.AddAsync(service);
    }

    public async Task<Service> UpdateServiceAsync(int id, UpdateServiceDto dto)
    {
        var service = await _serviceRepo.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Услуга с id={id} не найдена");

        service.Name = dto.Name;
        service.Description = dto.Description;
        service.Price = dto.Price;
        service.CategoryId = dto.CategoryId;
        service.CollectionId = dto.CollectionId;
        service.UpdatedAt = DateTime.UtcNow;

        await _serviceRepo.UpdateAsync(service);
        return service;
    }

    public async Task DeleteServiceAsync(int id)
        => await _serviceRepo.DeleteAsync(id);
}
