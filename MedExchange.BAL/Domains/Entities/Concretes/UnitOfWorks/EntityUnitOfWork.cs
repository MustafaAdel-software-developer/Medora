public class EntityUnitOfWork : BaseUnitOfWork<Entity>, IEntityUnitOfWork
{
    private readonly IEntityRepository _repository;

    public EntityUnitOfWork(IBaseRepository<Entity> repsitory, IEntityRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<TechnicalSupportReadDto> GetTechnicalSupportInfoByEntityId(Guid entityId)
    {
        return await _repository.ReadTechnicalSupportInfoByEntityId(entityId);
    }

    public async Task<List<EntitiesToBeJoinedCreateDto>> GetAllEntitiesToBeJoinedAsync(string userId)
    {
        return await _repository.GetAllEntitiesToBeJoinedAsyncWithSpecificFields(userId);
    }

    public async Task<EntityFavouritePracticesForReadDto> GetFavoritePracticesData(Guid favouritePracticeId)
    => await _repository.GetFavoritePracticesData(favouritePracticeId);

    public Task<string> GetEntityName(Guid entityId)
    => _repository.GetEntityName(entityId);

    public Task<string> GetDBAName(Guid entityId)
     => _repository.GetDBAName(entityId);

    public Task<DateTime> GetCreatedAt(Guid entityId)
    => _repository.GetCreatedAt(entityId);

    public Task<string> GetEntityImage(Guid entityId)
    => _repository.GetEntityImage(entityId);

    public Task<List<PracticesForReadDto>> GetAllPracticesExceptLoggedInPractice(Guid entityId, SieveModel sieveModel)
    => _repository.GetAllPracticesExceptLoggedInPractice(entityId, sieveModel);

    public Task<int> GetPracticesCountByEntityIdAndFilter(Guid entityId, SieveModel sieveModel)
    => _repository.GetPracticesCountByEntityIdAndFilter(entityId, sieveModel);

    public Task<List<Guid>> GetAllEntityIds()
    => _repository.GetAllEntityIds();

    public async Task<List<AllPracticesForAdminReadDto>> GetAllPracticesForAdmin(SieveModel sieveModel)
        => await _repository.GetAllPracticesForAdmin(sieveModel);

    public async Task<int> GetAllPracticesForAdminCountByFilterAndSort(SieveModel sieveModel)
        => await _repository.GetAllPracticesForAdminCountByFilterAndSort(sieveModel);

    public Task<List<Practices>> GetAllPracticesName()
    => _repository.GetAllPracticesName();

    public Task<List<Practices>> GetAllPracticesNameExceptEntityId(Guid entityId)
    => _repository.GetAllPracticesNameExceptEntityId(entityId);

    public Task<PracticeProfileForReadDto> GetPracticeProfileById(Guid practiceId, Guid currentEntityId)
    => _repository.GetPracticeProfileById(practiceId, currentEntityId);

}