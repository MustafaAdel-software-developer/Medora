namespace MedExchange.Common.Entities
{
    public class Invitations : BaseEntity
    {
        public Guid? EntityId { get; set; }
        public Entity Entity { get; set; }
        public string? ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public Status Status { get; set; } = Status.Pending;
        public DateTime? JoiningDate { get; set; } 
        public DateTime? ResendInvitationDate { get; set; } 
        public DateTime InvitationDate { get; set; }
        public string? InvitedBy { get; set; }
        public string? InvitedUserEmail { get; set; }
        public Roles StaffRole { get; set; }
        public bool IsProvider { get; set; }
    }
}