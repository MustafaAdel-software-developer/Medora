namespace MedExchange.BAL.Domains.EntityFavouritePractice.Concretes.UnitOfWorks;

public class EntityFavouritePracticesUnitOfWork : BaseUnitOfWork<EntityFavouritePractices>, IEntityFavouritePracticesUnitOfWork
{
    private readonly IEntityFavouritePracticesRepository _repository;

    public EntityFavouritePracticesUnitOfWork(IBaseRepository<EntityFavouritePractices> repsitory, IEntityFavouritePracticesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<EntityFavouritePracticesForReadDto>> EntityFavouritePractices(Guid entityId)
    => await _repository.EntityFavouritePractices(entityId);
}