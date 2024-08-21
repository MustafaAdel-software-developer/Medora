namespace MedExchange.BAL.Domains.EntityDocument.Concretes.Repositories
{
    public class EntityDocumentsRepository : BaseRepository<EntityDocuments>, IEntityDocumentsRepository
    {
        private readonly ISieveProcessor _sieveProcessor;

        public EntityDocumentsRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
        {
            _sieveProcessor = sieveProcessor;
        }

        public async Task<List<EntityDocumentsForDetailedReadDto>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel)
        {
            var queryableEntityDocuments = _table
                .AsNoTracking()
                .Where(ed => ed.EntityId == entityId)
                .Select(ed => new EntityDocumentsForDetailedReadDto
                {
                    Id = ed.Id,
                    DocumentTitle = ed.DocumentTitle,
                    InternalDescription = ed.InternalDescription,
                    ExternalDescription = ed.ExternalDescription,
                    DocumentId = ed.DocumentId,
                    DocLanguageId = ed.DocLanguageId,
                    Language =ed.DocLanguageId != null? ed.DocLanguage.Name : ed.DocLanguageCustom,
                });
            queryableEntityDocuments = _sieveProcessor.Apply(sieveModel, queryableEntityDocuments);
            var entityDocuments = await queryableEntityDocuments.ToListAsync();
            return entityDocuments;
        }
    }
}
