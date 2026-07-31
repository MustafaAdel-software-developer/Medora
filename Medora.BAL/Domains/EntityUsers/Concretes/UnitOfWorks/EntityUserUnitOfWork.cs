public class EntityUserUnitOfWork : BaseUnitOfWork<EntityUsers>, IEntityUserUnitOfWorks
{
    private readonly IEntityUserRepository _repository;

    public EntityUserUnitOfWork(IBaseRepository<EntityUsers> repsitory, IEntityUserRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<Guid>> GetEntityIdsExistsForUserAsync(string userId)
    {
        return await _repository.GetEntityIdsExistsForUser(userId);
    }

    public async Task<List<EntityUserForReadDto>> GetEntityUsers(Guid entityId, SieveModel sieveModel)
    {
        return await _repository.GetEntityUsers(entityId, sieveModel);
    }

    public async Task<List<string>> GetEntityUsersIds(Guid entityId)
   => await _repository.GetEntityUsersIds(entityId);

    public Task<List<EntityUsersProvidersForReadDto>> GetEntityUsersProviders(Guid entityId)
        => _repository.GetEntityUsersProviders(entityId);

    public async Task<List<PracticeUsersToImpersonateForReadDto>> GetPracticeUsersToImpersonate(Guid practiceId)
    => await _repository.GetPracticeUsersToImpersonate(practiceId);

    public async Task<List<EntityUserEnterForReadDto>> GetUserEntitiesById(string userId)
    {
        return await _repository.GetUserEntitiesById(userId);
    }

    public async Task<EntityUsers> IsUniqueIndexExist(Guid entityId, string userId)
    {
        return await _repository.IsUniqueIndexExist(entityId, userId);
    }

    public async Task<int> NumberOfEntityStaff(Guid entityId)
    => await _repository.NumberOfEntityStaff(entityId);

    public async Task<List<EntityUsers>> GetEntityUsersWithApplicationUsersAsync(Expression<Func<EntityUsers, bool>> expression)
    {
        return await _repository.GetEntityUsersWithApplicationUsersAsync(expression);
    }

}