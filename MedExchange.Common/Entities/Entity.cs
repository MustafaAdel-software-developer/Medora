namespace MedExchange.Common.Entities
{
    public class Entity : BaseEntity
    {
        public Entity()
        {
            Invitations = new HashSet<Invitations>();
            EntityUsers = new HashSet<EntityUsers>();
            JoiningRequests = new HashSet<JoiningRequests>();
            CardInfos = new HashSet<CardInfos>();
            BankAccountInfos = new HashSet<BankAccountInfos>();
            Locations = new HashSet<Locations>();
            Services = new HashSet<Services>();
            FavouritePractices = new HashSet<EntityFavouritePractices>();
            Entities = new HashSet<EntityFavouritePractices>();
            SavedServices = new HashSet<EntitySavedServices>();
            Questions = new HashSet<Questions>();
            BillableItems = new HashSet<BillableItems>();
            EntityNotes = new HashSet<EntityNotes>();
            EntityDocuments = new HashSet<EntityDocuments>();
            ExternalProviders = new HashSet<ExternalProviders>();
            Teams = new HashSet<Teams>();
            Settings = new HashSet<EntitySettings>();
            TemplateVariables = new HashSet<TemplateVariables>();
        }

        public string? DoingBusinessAsName { get; set; }
        public bool IsApproved { get; set; } = false;
        public Guid EntityPrincipalAddressId { get; set; }
        public Guid? RegisteredAgentAddressId { get; set; }
        public EntityType EntityType { get; set; }
        public string? TechnicalSupportName { get; set; }
        public string? TechnicalSupportPhoneNumber { get; set; }
        public string? TechnicalSupportEmail { get; set; }
        public bool IsRenderingEnabled { get; set; }
        public Guid? EntityImage { get; set; }
        public string? Description { get; set; }
        public decimal Fees { get; set; } = 20;
        public decimal ServiceChargeCapacity { get; set; } = 500;
        public decimal InternalPracticeFees { get; set; } = 8;
        public decimal SupplyFees { get; set; } = 8;
        public double BillableItemsDefaultFees { get; set; } = 8.00;
        public int MaxOrdersQuantity { get; set; } = 0;
        public bool IsMaxOrdersExceeded { get; set; }
        public bool IsHidden { get; set; }
        public ICollection<EntityUsers> EntityUsers { get; set; }
        public ICollection<ExternalProviders> ExternalProviders { get; set; }
        public ICollection<Invitations> Invitations { get; set; }
        public ICollection<CardInfos> CardInfos { get; set; }
        public ICollection<BankAccountInfos> BankAccountInfos { get; set; }
        public ICollection<JoiningRequests> JoiningRequests { get; set; }
        public ICollection<Locations> Locations { get; set; }
        public ICollection<ServiceCapabilities> ServiceCapabilities { get; set; }

        public ICollection<Services> Services { get; set; }
        public ICollection<EntityFavouritePractices> FavouritePractices { get; set; }
        public ICollection<EntityFavouritePractices> Entities { get; set; }
        public ICollection<EntitySavedServices> SavedServices { get; set; }
        public ICollection<Orders> Orders { get; set; }
        public ICollection<Questions> Questions { get; set; }
        public ICollection<BillableItems> BillableItems { get; set; }
        public ICollection<EntityNotes> EntityNotes { get; set; }
        public ICollection<EntityDocuments> EntityDocuments { get; set; }
        public ICollection<Teams> Teams { get; set; }
        public ICollection<EntitySettings> Settings { get; set; }
        public ICollection<TemplateVariables> TemplateVariables { get; set; }
        public Identifications Identifications { get; set; }
        public ApplicationUserRole ApplicationUserRole { get; set; }
    }
}