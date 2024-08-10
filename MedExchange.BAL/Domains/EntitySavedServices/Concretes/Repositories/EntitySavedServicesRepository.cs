namespace MedExchange.BAL.Domains.EntitySavedService.Concretes.Repositories;

public class EntitySavedServicesRepository : BaseRepository<EntitySavedServices>, IEntitySavedServicesRepository
{
    private readonly ISieveProcessor _sieveProcessor;

    public EntitySavedServicesRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }
}