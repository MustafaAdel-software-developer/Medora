namespace MedExchange.BAL.Domains.EntityDocument.Contracts.UnitOfWorks
{
    public interface IEntityDocumentsUnitOfWork:IBaseUnitOfWork<EntityDocuments>
    {
        Task<List<EntityDocumentsForDetailedReadDto>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel);
    }
}
