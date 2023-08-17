namespace MedExchange.Common.Entities
{
    public class Categories : BaseEntity
    {
        public Categories()
        {
            ServiceCategories = new HashSet<ServiceCategories>();
        }

        public string Key { get; set; }
        public string? ParentId { get; set; }
        public string? Description { get; set; }
        public bool IsSelectable { get; set; } = true;
        public ICollection<ServiceCategories> ServiceCategories { get; set; }
        public ICollection<ServiceCapabilityCategories> ServiceCapabilityCategories { get; set; }

    }
}