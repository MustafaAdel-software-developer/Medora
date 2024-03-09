namespace MedExchange.BAL.Domains.Invitation.Dtos
{
    public record SystemAdminInvitationsForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public Status Status { get; set; }
    }
}
