namespace MedExchange.BAL.Domains.EntityFavouritePractice.Contracts.UnitOfWorks;

public interface IEntityFavouritePracticesUnitOfWork : IBaseUnitOfWork<EntityFavouritePractices>
{
    Task<List<EntityFavouritePracticesForReadDto>> EntityFavouritePractices(Guid entityId);
}