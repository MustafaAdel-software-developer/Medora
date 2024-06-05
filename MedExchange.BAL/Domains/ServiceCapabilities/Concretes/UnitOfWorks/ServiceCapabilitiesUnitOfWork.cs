namespace MedExchange.BAL.Domains.ServiceCapabilities.Concretes.UnitOfWorks
{
    public class ServiceCapabilitiesUnitOfWork : BaseUnitOfWork<Common.Entities.ServiceCapabilities>, IServiceCapabilitiesUnitOfWork
    {
        private readonly IServiceCapabilitiesRepository _repository;

        public ServiceCapabilitiesUnitOfWork(IBaseRepository<Common.Entities.ServiceCapabilities> repsitory, IServiceCapabilitiesRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task<ServiceCapabilitiesForReadDto> GetServiceCapabilityByIdAsync(Guid id)
            => await _repository.GetServiceCapabilityByIdAsync(id);

        public async Task<Common.Entities.ServiceCapabilities?> GetByIdWithIncludesAsync(Guid id)
            => await _repository.GetByIdWithIncludesAsync(id);

        public async Task<List<ServiceCapabilitiesForReadDto>> GetAllServiceCapabilitiesAsync(Guid entityId)
            => await _repository.GetAllServiceCapabilitiesAsync(entityId);

        public async Task<Common.Entities.ServiceCapabilities?> GetAssociatedLocationsAsync(Guid capabilityId)
            => await _repository.GetAssociatedLocationsAsync(capabilityId);

        public async Task<List<ServiceCapabilitiesForReadDto>> GetServiceCapabilitiesForService(Guid entityId, HashSet<string> serviceCategoryKeys, List<Guid> serviceLocationIds)
            => await _repository.GetServiceCapabilitiesForService(entityId, serviceCategoryKeys, serviceLocationIds);

        public async Task<List<ServiceCapabilitiesForReadDto>> GetLocationCapabilities(Guid entityId, Guid locationId)
            => await _repository.GetLocationCapabilities(entityId, locationId);
    }
}
