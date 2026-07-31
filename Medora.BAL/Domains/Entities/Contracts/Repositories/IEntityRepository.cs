public interface IEntityRepository : IBaseRepository<Entity>
{
    Task<TechnicalSupportReadDto> ReadTechnicalSupportInfoByEntityId(Guid id);

    Task<List<EntitiesToBeJoinedCreateDto>> GetAllEntitiesToBeJoinedAsyncWithSpecificFields(string userId);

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