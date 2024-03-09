namespace MedExchange.BAL.Domains.Invitation.Dtos
{
    public record InvitationsQueueReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string InvitedUserEmail { get; set; }
        public DateTime InvitationDate { get; set; }
        public DateTime? ResendInvitationDate { get; set; }
        public Status Status { get; set; }
        [JsonIgnore]
        public Roles StaffRole { get; set; }
        public string Role { get; set; }
        public bool IsProvider { get; set; }
    }
}