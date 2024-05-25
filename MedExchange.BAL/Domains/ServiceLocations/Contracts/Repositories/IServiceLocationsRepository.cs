namespace MedExchange.BAL.Domains.ServiceLocation.Contracts.Repositories;

public interface IServiceLocationsRepository : IBaseRepository<ServiceLocations>
{
    Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId);

    Task<Guid> GetServiceLocationIdByLocationId(Guid locationId);

    Task<List<ServicesBySatateForReadDto>> GetServicesLocation(SieveModel sieveModel);

    Task<FilteredServicesForReadDto> GetFindServicesLocation(SieveModel sieveModel, FiltersForReadDto filtersForReadDto, Guid? entityId);

    Task<int> GetServiceCountByStates(SieveModel sieveModel);
}