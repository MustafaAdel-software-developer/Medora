namespace MedExchange.BAL.Domains.ServiceLocation.Concretes.UnitOfWorks;

public class ServiceLocationsUnitOfWork : BaseUnitOfWork<ServiceLocations>, IServiceLocationsUnitOfWork
{
    private readonly IServiceLocationsRepository _repository;

    public ServiceLocationsUnitOfWork(IBaseRepository<ServiceLocations> repsitory, IServiceLocationsRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId)
    => _repository.GetLocationsIdsByServiceId(serviceId);

    public Task<int> GetServiceCountByStates(SieveModel sieveModel)
    => _repository.GetServiceCountByStates(sieveModel);

    public Task<Guid> GetServiceLocationIdByLocationId(Guid locationId)
    => _repository.GetServiceLocationIdByLocationId(locationId);

    public Task<List<ServicesBySatateForReadDto>> GetServicesLocation(SieveModel sieveModel)
    => _repository.GetServicesLocation(sieveModel);

    public Task<FilteredServicesForReadDto> GetFindServicesLocation(SieveModel sieveModel, FiltersForReadDto filtersForReadDto, Guid? entityId)
    => _repository.GetFindServicesLocation(sieveModel, filtersForReadDto, entityId);
}