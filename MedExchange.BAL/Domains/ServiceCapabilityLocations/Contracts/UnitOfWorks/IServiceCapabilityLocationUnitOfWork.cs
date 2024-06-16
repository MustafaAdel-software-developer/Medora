namespace MedExchange.BAL.Domains.ServiceCapabilityLocation.Contracts.UnitOfWorks
{
    public interface IServiceCapabilityLocationsUnitOfWork : IBaseUnitOfWork<Common.Entities.ServiceCapabilityLocations>
    {
        Task HardDeleteByLocationAsync(Guid locationId);


    }
}
