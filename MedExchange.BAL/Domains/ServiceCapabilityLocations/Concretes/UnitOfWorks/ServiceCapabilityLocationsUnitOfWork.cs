namespace MedExchange.BAL.Domains.ServiceCapabilityLocation.Concretes.UnitOfWorks
{
    public class ServiceCapabilityLocationsUnitOfWork : BaseUnitOfWork<Common.Entities.ServiceCapabilityLocations>, IServiceCapabilityLocationsUnitOfWork
    {
        private readonly IServiceCapabilityLocationsRepository _repository;

        public ServiceCapabilityLocationsUnitOfWork(IBaseRepository<Common.Entities.ServiceCapabilityLocations> repsitory, IServiceCapabilityLocationsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task HardDeleteByLocationAsync(Guid locationId)
        {
            await _repository.HardDeleteByLocationAsync(locationId);
            await SaveChangesAsync();
        }
    }
}
