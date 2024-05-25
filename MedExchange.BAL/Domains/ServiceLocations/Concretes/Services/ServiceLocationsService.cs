namespace MedExchange.BAL.Domains.ServiceLocation.Concretes.Services;

public class ServiceLocationsService : IServiceLocationsService
{
    private readonly IServiceLocationsUnitOfWork _serviceLocationsUnitOfWork;
    private readonly IGenericService _genericService;
    private readonly ICurrentUser _currentUser;
    private readonly ILocationsUnitOfWork _locationsUnitOfWork;
    private readonly IServicesUnitOfWork _servicesUnitOfWork;

    public ServiceLocationsService(IServiceLocationsUnitOfWork serviceLocationsUnitOfWork, IGenericService genericService, ICurrentUser currentUser, ILocationsUnitOfWork locationsUnitOfWork, IServicesUnitOfWork servicesUnitOfWork)
    {
        _serviceLocationsUnitOfWork = serviceLocationsUnitOfWork;
        _genericService = genericService;
        _currentUser = currentUser;
        _locationsUnitOfWork = locationsUnitOfWork;
        _servicesUnitOfWork = servicesUnitOfWork;
    }

    public async Task<List<ServiceLocations>> AddRangeAsync(IEnumerable<ServiceLocations> entities)
    => await _serviceLocationsUnitOfWork.AddRangeAsync(entities);

    public async Task<List<Guid>> GetLocationsIdsByServiceId(Guid serviceId)
    => await _serviceLocationsUnitOfWork.GetLocationsIdsByServiceId(serviceId);

    public async Task<Guid> GetServiceLocationIdByLocationId(Guid locationId)
    => await _serviceLocationsUnitOfWork.GetServiceLocationIdByLocationId(locationId);
    public async Task<Response> UpdateLocationInService(ServiceLocationUpdateDto dto)
    {
        var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
        var authRec = await _locationsUnitOfWork
            .IsRecordExistByExpressionAsync(l => l.Id == dto.LocationId && l.EntityId == tokenEntityId);
        if (!authRec)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
        var entityIdSecurityCheck = await _servicesUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == dto.ServiceId, i => i.EntityId);
        if (entityIdSecurityCheck != tokenEntityId)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

        var serviceLocationRecord = await _serviceLocationsUnitOfWork.ReadRecordByExpressionAsync(sl=>sl.ServiceId== dto.ServiceId && sl.LocationId== dto.LocationId);
        if(serviceLocationRecord == null) 
        {
            var serviceLocation = new ServiceLocations
            {
                LocationId = dto.LocationId,
                ServiceId = dto.ServiceId,
                IsDefault = false,
                IsEnabled=dto.IsEnabled
            };
            await _serviceLocationsUnitOfWork.CreateAsync(serviceLocation);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Location));
        }
        else
        {
            serviceLocationRecord.IsEnabled=dto.IsEnabled;
            await _serviceLocationsUnitOfWork.UpdateAsync(serviceLocationRecord);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Location));
        }
    }
}