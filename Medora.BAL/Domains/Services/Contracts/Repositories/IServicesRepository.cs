public interface IServicesRepository : IBaseRepository<Services>
{
    Task<List<BestSellingServicesReadDto>> GetBestSellingServices(Guid entityId, int days);

    Task<int> GetInProgressServices(Guid entityId, int days);

    Task<int> NumberOfEntityServices(Guid entityId);

    Task<Guid> GetEntityIdByServiceId(Guid serviceId);

    Task<List<ServicesForReadDto>> GetAllServices(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys);

    Task<List<LandingServicesForReadDto>> GetLandingServices(SieveModel sieveModel);

    Task<ServicesForReadDto> GetServiceData(Guid serviceId);

    Task<List<EntityServicesForReadDto>> GetEntityServicesForPracticeProfile(Guid entityId);

    Task<int> GetServicesCountExceptLoggedInEntity(Guid entityId);

    Task<int> GetFindServicesCountByFilterQuery(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys);

    Task<int> GetLandingPageServicesCountByFilterQuery(SieveModel sieveModel);

    Task<List<Guid>> GetAllServicesIdsByEntityId(Guid entityId);

    Task<List<EntityServicesForReadDto>> GetEntityServices(Guid entityId, SieveModel sieveModel);

    Task<string> GetServiceName(Guid serviceId);

    Task<ServiceWizardForReadDto> GetServiceWizard(Guid serviceId);

    Task<int> GetEntityServicesCountByEntityId(Guid entityId, SieveModel sieveModel);
    Task<List<ServicesForReadDto>> GetServicesByCategoryOrChild(Guid entityId, string categoryKey);
    Task<HashSet<string>> GetServiceCategoryKeysByServiceId(Guid serviceId);
}