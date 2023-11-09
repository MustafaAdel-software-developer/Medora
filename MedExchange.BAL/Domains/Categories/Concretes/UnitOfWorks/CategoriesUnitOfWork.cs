namespace MedExchange.BAL.Domains.Categories.Concretes.UnitOfWorks;

public class CategoriesUnitOfWork : BaseUnitOfWork<Common.Entities.Categories>, ICategoriesUnitOfWork
{
    private readonly ICategoriesRepository _repository;
    private readonly IGenericService _genericService;

    public CategoriesUnitOfWork(IBaseRepository<Common.Entities.Categories> repsitory, ICategoriesRepository repository, IGenericService genericService) : base(repsitory)
    {
        _repository = repository;
        _genericService = genericService;
    }

    public async Task<List<CategoriesForReadDto>> GetAllCategories()
    {
        var categories = await _repository.GetAllCategories();
        return await _genericService.GetDtoAsATreeTask(categories);
    }

    public async Task<List<string>> GetAllAncestorsIncludingSelfAsync(HashSet<string> categoryKeys)
        => await _repository.GetAllAncestorsIncludingSelfAsync(categoryKeys);

    public async Task<List<Guid>> GetAllChildCategoryIds(string parentKey)
        => await _repository.GetAllChildCategoryIdsAsync(parentKey);

    public async Task<List<string>> GetAllChildrenIncludingSelfAsync(HashSet<string> parentCategoryKeys)
        => await _repository.GetAllChildrenIncludingSelfAsync(parentCategoryKeys);
}