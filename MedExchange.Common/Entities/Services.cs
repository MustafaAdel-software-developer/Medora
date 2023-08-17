namespace MedExchange.Common.Entities
{
    public class Services : BaseEntity
    {
        public Services()
        {
            ServiceLocations = new HashSet<ServiceLocations>();
            ServiceBillableItems = new HashSet<ServiceBillableItems>();
            Orders = new HashSet<Orders>();
            SavedServices = new HashSet<EntitySavedServices>();
            serviceCategories = new HashSet<ServiceCategories>();
        }
        public string ServiceJson { get; set; }
        public ServiceType ServiceType { get; set; }
        public string? Description { get; set; }
        public decimal MinFees { get; set; }
        public bool IsTemplate { get; set; } = false;
        public bool SendCheckInPass { get; set; } 
        public bool IsPublished { get; set; }
        public bool InternalOnly { get; set; } = false;
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public ICollection<ServiceLocations> ServiceLocations { get; set; }
        public ICollection<ServiceBillableItems> ServiceBillableItems { get; set; }
        public ICollection<ServiceCategories> serviceCategories { get; set; }
        public ICollection<EntitySavedServices> SavedServices { get; set; }
        public ICollection<Orders> Orders { get; set; }
    }
}