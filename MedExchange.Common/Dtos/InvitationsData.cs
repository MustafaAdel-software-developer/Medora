namespace MedExchange.BAL.Domains.Dtos
{
    public record InvitationsData
    {
        public Guid Id { get; set; }
        public string EntityId { get; set; }
        public string EntityName { get; set; }
        public string InvitationDate { get; set; }
        public string InvitationId { get; set; }
        public string StaffRole { get; set; }
        public string? IsProvider { get; set; }
    }
}