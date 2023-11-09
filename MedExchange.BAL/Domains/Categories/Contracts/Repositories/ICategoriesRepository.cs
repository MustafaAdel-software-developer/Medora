namespace MedExchange.BAL.Domains.Categories.Contracts.Repositories;

public interface ICategoriesRepository : IBaseRepository<Common.Entities.Categories>
{
    Task<List<CategoriesForReadDto>> GetAllCategories();
    Task<List<string>> GetAllAncestorsIncludingSelfAsync(HashSet<string> categoryKeys);
    Task<List<string>> GetAllChildrenIncludingSelfAsync(HashSet<string> parentCategoryKeys);
    Task<List<Guid>> GetAllChildCategoryIdsAsync(string parentKey);
}