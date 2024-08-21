namespace MedExchange.BAL.Domains.EntityDocument.Concretes.UnitOfWorks
{
    public class EntityDocumentsUnitOfWork : BaseUnitOfWork<EntityDocuments>, IEntityDocumentsUnitOfWork
    {
        public readonly IEntityDocumentsRepository _repository;
        public EntityDocumentsUnitOfWork(IEntityDocumentsRepository repsitory) : base(repsitory)
        {
            _repository = repsitory;
        }

        public async Task<List<EntityDocumentsForDetailedReadDto>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel)
        => await _repository.GetAllEntityDocuments(entityId, sieveModel);
    }
}
