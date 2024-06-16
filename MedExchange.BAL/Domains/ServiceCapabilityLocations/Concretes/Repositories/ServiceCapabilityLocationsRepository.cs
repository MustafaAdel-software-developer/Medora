namespace MedExchange.BAL.Domains.ServiceCapabilityLocation.Concretes.Repositories
{
    public class ServiceCapabilityLocationsRepository : BaseRepository<Common.Entities.ServiceCapabilityLocations>, IServiceCapabilityLocationsRepository
    {
        public ServiceCapabilityLocationsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task HardDeleteByLocationAsync(Guid locationId)
        {
            var relationsToDelete = await _table
                .Where(scl => scl.LocationId == locationId)
                .ToListAsync();

            if (relationsToDelete.Any())
            {
                _table.RemoveRange(relationsToDelete);
            }
        }

    }
}
