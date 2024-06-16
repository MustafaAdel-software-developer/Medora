namespace MedExchange.BAL.Domains.ServiceCapabilityLocation.Contracts.Repositories
{
    public interface IServiceCapabilityLocationsRepository : IBaseRepository<Common.Entities.ServiceCapabilityLocations>
    {
        Task HardDeleteByLocationAsync(Guid locationId);
        
    }
}
