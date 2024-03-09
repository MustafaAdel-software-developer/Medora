namespace MedExchange.BAL.Domains.Invitation.Dtos
{
    public class InvitationsAsAProviderDto
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public bool IsReDueDiligence { get; set; }
        public Guid IdentificationId { get; set; }
    }
}
