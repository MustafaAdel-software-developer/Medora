public interface ILocationsRepository : IBaseRepository<Locations>
{
    Task<List<Locations>> GetLocationsByEntityId(Guid entityId, bool isEnabled);
    Task<List<LocationForReadDto>> GetLocationsDetailsByIds(List<Guid> ids);

    Task<List<Guid>> GetLocationsIdByEntityId(Guid entityId);

    Task<Guid> GetAddressIdByLocationId(Guid locationId);

    Task<string> GetLocationName(Guid locationId);

    Task<Guid> GetEntityPrincipalLocationByEntityId(Guid entityId);
}