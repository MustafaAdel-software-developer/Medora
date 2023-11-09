namespace MedExchange.BAL.Domains.Categories.Contracts.UnitOfWorks;

public interface ICategoriesUnitOfWork : IBaseUnitOfWork<Common.Entities.Categories>
{
    Task<List<CategoriesForReadDto>> GetAllCategories();
    Task<List<string>> GetAllAncestorsIncludingSelfAsync(HashSet<string> categoryKeys);
    Task<List<Guid>> GetAllChildCategoryIds(string parentKey);
    Task<List<string>> GetAllChildrenIncludingSelfAsync(HashSet<string> parentCategoryKeys);
}