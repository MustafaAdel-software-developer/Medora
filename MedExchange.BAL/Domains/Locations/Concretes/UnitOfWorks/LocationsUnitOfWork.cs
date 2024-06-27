public class LocationsUnitOfWork : BaseUnitOfWork<Locations>, ILocationsUnitOfWork
{
    private readonly ILocationsRepository _repository;
    private readonly IServiceCapabilitiesUnitOfWork _serviceCapabilitiesUnitOfWork;
    private readonly IServicesUnitOfWork _servicesUnitOfWork;

    public LocationsUnitOfWork(IBaseRepository<Locations> repsitory, ILocationsRepository repository, IServiceCapabilitiesUnitOfWork serviceCapabilitiesUnitOfWork, IServicesUnitOfWork servicesUnitOfWork) : base(repsitory)
    {
        _repository = repository;
        _serviceCapabilitiesUnitOfWork = serviceCapabilitiesUnitOfWork;
        _servicesUnitOfWork = servicesUnitOfWork;
    }

    public async Task<List<Locations>> GetLocationsByEntityId(Guid entityId, bool isEnabled)
    {
        return await _repository.GetLocationsByEntityId(entityId,isEnabled);
    }
    public async Task<List<LocationForReadDto>> GetLocationsDetailsByIds(List<Guid> ids)
        => await _repository.GetLocationsDetailsByIds(ids);
    public async Task<Response> DeleteEntityLocation(Guid id)
    {
        var result = await IsRecordExistByExpressionAsync(l => l.Id == id);
        if (result is false) return new Response { Status = ResponseMessages.Error, Message = ResponseMessages.NotFound(ResponseMessages.Location) };
        await _repository.DeleteAsync(id);
        return null;
    }

    public Task<List<Guid>> GetLocationsIdByEntityId(Guid entityId)
                => _repository.GetLocationsIdByEntityId(entityId);

    public Task<string> GetLocationName(Guid locationId)
                => _repository.GetLocationName(locationId);

    public Task<Guid> GetAddressIdByLocationId(Guid locationId)
                => _repository.GetAddressIdByLocationId(locationId);

    public async Task<Guid> GetEntityPrincipalLocationByEntityId(Guid entityId)
    => await _repository.GetEntityPrincipalLocationByEntityId(entityId);

    public async Task<List<ServiceCapabilitiesForReadDto>> GetLocationCapabilities(Guid entityId, Guid locationId)
    => await _serviceCapabilitiesUnitOfWork.GetLocationCapabilities(entityId, locationId);

    public async Task<List<ServiceCapabilitiesForReadDto>> GetServiceMatchingCapabilities(Guid entityId, Guid locationId, Guid serviceId)
    {
        // Get service categories first
        var serviceCategoryKeys = await _servicesUnitOfWork.GetServiceCategoryKeysByServiceId(serviceId);

        return await _serviceCapabilitiesUnitOfWork
            .GetServiceCapabilitiesForService(entityId, serviceCategoryKeys, new List<Guid> { locationId });
    }
}