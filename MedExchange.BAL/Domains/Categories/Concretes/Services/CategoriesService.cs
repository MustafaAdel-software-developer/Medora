namespace MedExchange.BAL.Domains.Categories.Concretes.Services;

public class CategoriesService : ICategoriesService
{
    private readonly IBaseUnitOfWork<ServiceCategories> _categoriesServiceUnitOfWork;
    private readonly IGenericService _genericService;
    private readonly ICurrentUser _currentUser;
    private readonly IEntityUnitOfWork _entityUnitOfWork;
    private readonly ApplicationDbContext _context;

    public CategoriesService(IBaseUnitOfWork<ServiceCategories> categoriesServiceUnitOfWork, IGenericService genericService, ICurrentUser currentUser, IEntityUnitOfWork entityUnitOfWork, ApplicationDbContext context)
    {
        _categoriesServiceUnitOfWork = categoriesServiceUnitOfWork;
        _genericService = genericService;
        _currentUser = currentUser;
        _entityUnitOfWork = entityUnitOfWork;
        _context = context;
    }

    public async Task<OneOf<List<CategoriesForReadDto>, Response>> GetServiceCategoriesByServiceId(Guid entityId, Guid serviceId)
    {
        var entityIdFromToken = Guid.Parse(_currentUser.GetEntityId());

        if (entityIdFromToken != entityId)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

        var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsDeleted && e.IsEnabled, null, false);

        if (result is not null)
            return result;

        var categoriesTree = new List<CategoriesForReadDto>();

        var categories = await _categoriesServiceUnitOfWork.GetSelectedColumnsByConditionToListAsync(sc => sc.ServiceId == serviceId, sc => new CategoriesForReadDto
        {
            Key = sc.Categories.Key,
            ParentId = sc.Categories.ParentId,
            Name = sc.Categories.Name,
            Description = sc.Categories.Description,
            IsSelectable = sc.Categories.IsSelectable
        });

        if (categories is null || categories.Count == 0)
        {
            return categoriesTree;
        }

        return await _genericService.GetDtoAsATreeTask(categories);
    }

    public async Task<OneOf<List<CategoriesForReadDto>, Response>> GetServicesCategories(Guid entityId)
    {
        var entityIdFromToken = Guid.Parse(_currentUser.GetEntityId());

        if (entityIdFromToken != entityId)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

        var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsDeleted && e.IsEnabled, null, false);

        if (result is not null)
            return result;

        var categories = await _context.Set<ServiceCategories>()
            .Where(sc => sc.Categories != null)
            .Select(sc => new CategoriesForReadDto()
            {
                Name = sc.Categories.Name,
                Description = sc.Categories.Description,
                ParentId = sc.Categories.ParentId,
                Key = sc.Categories.Key,
                IsSelectable = sc.Categories.IsSelectable
            })
            .GroupBy(c => c.Key)
            .Select(g => g.First())
            .ToListAsync();

        return await _genericService.GetDtoAsATreeTask(categories);
    }
}