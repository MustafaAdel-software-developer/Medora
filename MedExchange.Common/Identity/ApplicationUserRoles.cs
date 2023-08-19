namespace MedExchange.Common.Identity
{
    public class ApplicationUserRole : IdentityUserRole<string>
    {
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsEnabled { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
    }
}