using Kvalik26.Models;

namespace Kvalik26.Services;

public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize);
public record CreateServiceDto(string Name, string Description, decimal Price, int CategoryId, int CollectionId);
public record UpdateServiceDto(string Name, string Description, decimal Price, int CategoryId, int CollectionId);

public interface IServiceCatalogService
{
    Task<PagedResult<Service>> GetServicesAsync(int page, int pageSize, int? collectionId, bool sortAlpha);
    Task<Service> CreateServiceAsync(CreateServiceDto dto);
    Task<Service> UpdateServiceAsync(int id, UpdateServiceDto dto);
    Task DeleteServiceAsync(int id);
}
