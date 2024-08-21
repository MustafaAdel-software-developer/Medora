namespace MedExchange.BAL.Domains.EntityDocument.Contracts.Repositories
{
    public interface IEntityDocumentsRepository:IBaseRepository<EntityDocuments>
    {
        Task<List<EntityDocumentsForDetailedReadDto>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel);
    }
}
