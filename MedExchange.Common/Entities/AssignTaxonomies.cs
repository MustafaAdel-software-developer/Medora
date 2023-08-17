namespace MedExchange.Common.Entities
{
    public class AssignTaxonomies : BaseEntity
    {
        public bool IsPrimary { get; set; } = false;
        public int TaxonomyId { get; set; }
        public Taxonomies Taxonomy { get; set; }
        public Guid IdentifierId { get; set; }
        public Identifications Identifier { get; set; }
    }
}