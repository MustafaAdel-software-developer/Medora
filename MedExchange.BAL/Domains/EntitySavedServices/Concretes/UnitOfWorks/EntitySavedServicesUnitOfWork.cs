namespace MedExchange.BAL.Domains.EntitySavedService.Concretes.UnitOfWorks;

public class EntitySavedServicesUnitOfWork : BaseUnitOfWork<EntitySavedServices>, IEntitySavedServicesUnitOfWork
{
    private readonly IEntitySavedServicesRepository _repository;

    public EntitySavedServicesUnitOfWork(IBaseRepository<EntitySavedServices> repsitory, IEntitySavedServicesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }
}