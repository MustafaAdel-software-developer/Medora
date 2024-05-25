namespace MedExchange.BAL.Domains.ServiceLocation.Contracts.UnitOfWorks;

public interface IServiceLocationsUnitOfWork : IBaseUnitOfWork<ServiceLocations>
{
    Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId);

    Task<Guid> GetServiceLocationIdByLocationId(Guid locationId);

    Task<List<ServicesBySatateForReadDto>> GetServicesLocation(SieveModel sieveModel);

    Task<FilteredServicesForReadDto> GetFindServicesLocation(SieveModel sieveModel, FiltersForReadDto filtersForReadDto, Guid? entityId);

    Task<int> GetServiceCountByStates(SieveModel sieveModel);
}