public class ServicesUnitOfWork : BaseUnitOfWork<Services>, IServicesUnitOfWork
{
    private readonly IServicesRepository _repository;

    public ServicesUnitOfWork(IBaseRepository<Services> repsitory, IServicesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<BestSellingServicesReadDto>> GetBestSellingServices(Guid entityId, int days)
    {
        return await _repository.GetBestSellingServices(entityId, days);
    }

    public async Task<int> GetInProgressServices(Guid entityId, int days)
        => await _repository.GetInProgressServices(entityId, days);

    public async Task<List<ServicesForReadDto>> GetAllServices(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys)
    => await _repository.GetAllServices(sieveModel, myServicesOnly, categoriesKeys);

    public async Task<Guid> GetEntityIdByServiceId(Guid serviceId)
            => await _repository.GetEntityIdByServiceId(serviceId);

    public async Task<List<EntityServicesForReadDto>> GetEntityServicesForPracticeProfile(Guid entityId)
    => await _repository.GetEntityServicesForPracticeProfile(entityId);

    public async Task<ServicesForReadDto> GetServiceData(Guid serviceId)
    => await _repository.GetServiceData(serviceId);

    public async Task<int> NumberOfEntityServices(Guid entityId)
    => await _repository.NumberOfEntityServices(entityId);

    public async Task<List<LandingServicesForReadDto>> GetLandingServices(SieveModel sieveModel)
    => await _repository.GetLandingServices(sieveModel);

    public async Task<int> GetServicesCountExceptLoggedInEntity(Guid entityId)
    => await _repository.GetServicesCountExceptLoggedInEntity(entityId);

    public async Task<int> GetFindServicesCountByFilterQuery(SieveModel sieveModel, bool myServicesOnly, List<string> categoriesKeys)
    => await _repository.GetFindServicesCountByFilterQuery(sieveModel, myServicesOnly, categoriesKeys);

    public Task<List<Guid>> GetAllServicesIdsByEntityId(Guid entityId)
    => _repository.GetAllServicesIdsByEntityId(entityId);

    public async Task<List<EntityServicesForReadDto>> GetEntityServices(Guid entityId, SieveModel sieveModel)
    => await _repository.GetEntityServices(entityId, sieveModel);

    public async Task<string> GetServiceName(Guid serviceId)
    {
        return await _repository.GetServiceName(serviceId);
    }

    public Task<int> GetLandingPageServicesCountByFilterQuery(SieveModel sieveModel)
    => _repository.GetLandingPageServicesCountByFilterQuery(sieveModel);

    public async Task<ServiceWizardForReadDto> GetServiceWizard(Guid serviceId)
    => await _repository.GetServiceWizard(serviceId);

    public async Task<int> GetEntityServicesCountByEntityId(Guid entityId, SieveModel sieveModel)
    => await _repository.GetEntityServicesCountByEntityId(entityId, sieveModel);

    public async Task<List<ServicesForReadDto>> GetServicesByCategoryOrChild(Guid entityId, string categorykey)
        => await _repository.GetServicesByCategoryOrChild(entityId, categorykey);

    public async Task<HashSet<string>> GetServiceCategoryKeysByServiceId(Guid serviceId)
        => await _repository.GetServiceCategoryKeysByServiceId(serviceId);
}