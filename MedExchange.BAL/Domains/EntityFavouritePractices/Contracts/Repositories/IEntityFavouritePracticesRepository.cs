namespace MedExchange.BAL.Domains.EntityFavouritePractice.Contracts.Repositories;

public interface IEntityFavouritePracticesRepository : IBaseRepository<EntityFavouritePractices>
{
    Task<List<EntityFavouritePracticesForReadDto>> EntityFavouritePractices(Guid entityId);
}