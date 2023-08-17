namespace MedExchange.Common.Entities
{
    public class JoiningRequests : BaseEntity
    {
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public bool? IsApproved { get; set; } = false;
        public Status Status { get; set; } = Status.Pending;
        public DateTime RequestDate { get; set; }
        public DateTime? JoiningDate { get; set; }
        public string? ApprovedBy { get; set; }
        public string? DeniedBy { get; set; }
    }
}