public interface IEntityUserUnitOfWorks : IBaseUnitOfWork<EntityUsers>
{
    Task<EntityUsers> IsUniqueIndexExist(Guid entityId, string userId);

    Task<List<EntityUserEnterForReadDto>> GetUserEntitiesById(string userId);

    Task<List<EntityUserForReadDto>> GetEntityUsers(Guid entityId, SieveModel sieveModel);

    Task<List<Guid>> GetEntityIdsExistsForUserAsync(string userId);

    Task<List<EntityUsersProvidersForReadDto>> GetEntityUsersProviders(Guid entityId);

    Task<int> NumberOfEntityStaff(Guid entityId);
    Task<List<string>> GetEntityUsersIds(Guid entityId);
    Task<List<PracticeUsersToImpersonateForReadDto>> GetPracticeUsersToImpersonate(Guid practiceId);
    Task<List<EntityUsers>> GetEntityUsersWithApplicationUsersAsync(Expression<Func<EntityUsers, bool>> expression);
}