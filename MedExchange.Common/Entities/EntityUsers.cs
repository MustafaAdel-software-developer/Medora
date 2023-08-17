namespace MedExchange.Common.Entities
{
    public class EntityUsers : BaseEntity
    {
        public EntityUsers()
        {
            EntityUserNotifications = new HashSet<EntityUserNotifications>();
            TeamsEntityUsers = new HashSet<TeamsEntityUsers>();
            Preferences = new HashSet<EntityUserPreferences>();
        }
        public bool IsOwner { get; set; } = false;
        public bool IsApproved { get; set; } = false;
        public bool IsCertified { get; set; } = false;
        public bool IsEnabled { get; set; } = false;
        public bool IsProvider { get; set; } = false;
        public DateTime? LastCertifiedDate { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public PaymentCustomers PaymentCustomer { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public ICollection<EntityUserNotifications> EntityUserNotifications { get; set; }
        public ICollection<TeamsEntityUsers> TeamsEntityUsers { get; set; }
        public ICollection<EntityUserPreferences> Preferences { get; set; }

    }
}