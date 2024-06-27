namespace MedExchange.BAL.Domains.Location.Contracts.Services
{
    public interface ILocationService
    {
        Task<OneOf<List<LocationForReadDto>, Response>> GetLocationsByEntityId(Guid entityId, Guid? serviceId, bool isEnabled);
        Task<OneOf<LocationForReadDto, Response>> CreateEntityLocation(Guid entityId, LocationForCreateDto locationDto);
        Task<OneOf<LocationForReadDto, Response>> UpdateEntityLocation(Guid id, LocationForUpdateDto dto);
        Task<OneOf< Response, List<ItemInServicesDto>>> UpdateEnableOfEntityLocation(Guid id, bool isForced);
        Task<OneOf<List<LocationForReadDto>, Response>> GetLocationsDetailsByIds(List<Guid> ids);
        Task<OneOf<Response, List<ItemInServicesDto>>> DeleteEntityLocation(Guid id);
        Task<OneOf<List<LocationServicesReadDto>, Response>> GetLocationServices(Guid locationId);
        Task<OneOf<List<LocationForReadDto>, Response>> GetServiceEnabledLocations(List<Guid> ids, Guid serviceId);
        Task<OneOf<List<LocationForReadDto>, Response>> GetAllServiceLocations(List<Guid> ids, Guid serviceId);
    }
}