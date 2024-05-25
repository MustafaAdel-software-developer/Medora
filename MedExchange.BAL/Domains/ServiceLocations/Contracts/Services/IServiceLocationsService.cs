namespace MedExchange.BAL.Domains.ServiceLocation.Contracts.Services;

public interface IServiceLocationsService
{
    Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId);

    Task<Guid> GetServiceLocationIdByLocationId(Guid locationId);

    Task<List<ServiceLocations>> AddRangeAsync(IEnumerable<ServiceLocations> entities);
    Task<Response> UpdateLocationInService(ServiceLocationUpdateDto dto);
}