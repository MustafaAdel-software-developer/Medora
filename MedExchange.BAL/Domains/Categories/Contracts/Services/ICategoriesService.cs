namespace MedExchange.BAL.Domains.Categories.Contracts.Services;

public interface ICategoriesService
{
    Task<OneOf<List<CategoriesForReadDto>, Response>> GetServiceCategoriesByServiceId(Guid entityId, Guid serviceId);

    Task<OneOf<List<CategoriesForReadDto>, Response>> GetServicesCategories(Guid entityId);
}