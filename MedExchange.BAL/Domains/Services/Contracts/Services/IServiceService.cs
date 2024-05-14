namespace MedExchange.BAL.Domains.Service.Contracts.Service;

public interface IServiceService
{
    Task<OneOf<List<ServiceLocationsForReadDto>, Response>> AssignServiceLocations(ServiceLocationsForCreateDto dto);

    Task<OneOf<List<ServiceLocationsForReadDto>, Response>> GetServiceLocations(Guid serviceId);

    Task<OneOf<FindServicesForReadDto, Response>> GetAllServices(SieveModel sieveModel, FiltersForReadDto filtersForReadDto);

    Task<LandingPageServicesForReadDto> GetLandingPageServices(SieveModel sieveModel, string searchState);

    Task<EntitySavedServicesForReadDto> SaveService(EntitySavedServicesForCreateDto dto);

    Task<Response> UnSaveService(Guid entityId, Guid serviceId);

    Task<Response> CheckServiceAttachedToOrders(Guid id);

    Task<OneOf<FindServicesForReadDto, Response>> GetEntitySavedServices(Guid entityId, SieveModel sieveModel,
        FiltersForReadDto filtersForReadDto);
    Task<ServicesForReadDto> GetServiceData(Guid serviceId);

    Task<OneOf<Response, Guid>> CreateServiceWizard(Guid entityId, ServicesForCreateDto entityDto);

    Task<OneOf<EntityServicesForReadDto, Response>> EditEnableService(Guid serviceId, bool isEnabled);

    Task<Response> BulkDeleteServicesAsync(List<Guid> servicesIds);

    Task<Response> BulkUpdateServicesAsync(BulkUpdateServicesDto dto);

    Task<Response> UpdateServiceWizard(Guid serviceId, ServiceWizardUpdateDto entityDto);

    Task<OneOf<ServiceWizardForReadDto, Response>> GetServiceWizard(Guid serviceId);
}