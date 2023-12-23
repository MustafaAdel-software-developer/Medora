public interface IEntityUnitOfWork : IBaseUnitOfWork<Entity>
{
    Task<TechnicalSupportReadDto> GetTechnicalSupportInfoByEntityId(Guid entityId);

    Task<List<EntitiesToBeJoinedCreateDto>> GetAllEntitiesToBeJoinedAsync(string userId);

    Task<EntityFavouritePracticesForReadDto> GetFavoritePracticesData(Guid favouritePracticeId);

    Task<string> GetEntityName(Guid entityId);

    Task<string> GetDBAName(Guid entityId);

    Task<DateTime> GetCreatedAt(Guid entityId);
    Task<string> GetEntityImage(Guid entityId);
    Task<List<PracticesForReadDto>> GetAllPracticesExceptLoggedInPractice(Guid entityId, SieveModel sieveModel);
    Task<int> GetPracticesCountByEntityIdAndFilter(Guid entityId, SieveModel sieveModel);
    Task<List<Guid>> GetAllEntityIds();
    Task<List<AllPracticesForAdminReadDto>> GetAllPracticesForAdmin(SieveModel sieveModel);
    Task<int> GetAllPracticesForAdminCountByFilterAndSort(SieveModel sieveModel);
    Task<List<Practices>> GetAllPracticesName();
    Task<List<Practices>> GetAllPracticesNameExceptEntityId(Guid entityId);
    Task<PracticeProfileForReadDto> GetPracticeProfileById(Guid practiceId, Guid currentEntityId);
}