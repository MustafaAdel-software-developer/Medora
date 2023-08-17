namespace MedExchange.Common.Entities
{
    public class Taxonomies : BaseEntity
    {
        public int Key { get; set; }
        public int? ParentId { get; set; }
        public string? Code { get; set; }
        public string? Label { get; set; }
        public string? Description { get; set; }
        public int Weight { get; set; }
        public ICollection<AssignTaxonomies> AssignTaxonomies { get; set; } = new HashSet<AssignTaxonomies>();
    }
}