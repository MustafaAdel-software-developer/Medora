namespace MedExchange.BAL.Domains.EntityDocument.SieveConfiguration
{
    public class EntityDocumentsSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<EntityDocuments>(ed => ed.DocumentTitle)
                    .CanFilter().CanSort();
            mapper.Property<EntityDocuments>(ed => ed.InternalDescription)
                    .CanFilter().CanSort();
            mapper.Property<EntityDocumentsForReadDto>(ed => ed.DocumentTitle)
                    .CanFilter().CanSort();
            mapper.Property<EntityDocumentsForReadDto>(ed => ed.DocumentDescription)
                    .CanFilter().CanSort();
            mapper.Property<EntityDocumentsForDetailedReadDto>(ed => ed.DocLanguageId)
                    .CanFilter().CanSort();
        }
    }
}
