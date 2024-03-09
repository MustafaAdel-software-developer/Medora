namespace MedExchange.BAL.Domains.Invitation.Dtos
{
    public class InvitationUpdateRequest
    {
        public string DecodedEntityId { get; set; }
        public string DecodedInvitationId { get; set; }
        public string DecodedInvitationDate { get; set; }
        public Status InvitationStatus { get; set; }
        public string DecodedEmail { get; set; }
        public string StaffRole { get; set; }
        public string? IsProvider { get; set; }
    }
}
