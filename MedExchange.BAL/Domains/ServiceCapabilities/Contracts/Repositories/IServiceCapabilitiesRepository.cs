namespace MedExchange.BAL.Domains.ServiceCapabilities.Contracts.Repositories
{
    public interface IServiceCapabilitiesRepository : IBaseRepository<Common.Entities.ServiceCapabilities>
    {
        Task<ServiceCapabilitiesForReadDto> GetServiceCapabilityByIdAsync(Guid id);
        Task<Common.Entities.ServiceCapabilities?> GetByIdWithIncludesAsync(Guid id);
        Task<List<ServiceCapabilitiesForReadDto>> GetAllServiceCapabilitiesAsync(Guid entityId);
        Task<Common.Entities.ServiceCapabilities?> GetAssociatedLocationsAsync(Guid capabilityId);
        Task<List<ServiceCapabilitiesForReadDto>> GetServiceCapabilitiesForService(Guid entityId, HashSet<string> serviceCategoryKeys, List<Guid> serviceLocationIds);
        Task<List<ServiceCapabilitiesForReadDto>> GetLocationCapabilities(Guid entityId, Guid locationId);
    }
}
