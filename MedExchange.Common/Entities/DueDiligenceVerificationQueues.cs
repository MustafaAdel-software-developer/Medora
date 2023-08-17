namespace MedExchange.Common.Entities
{
    public class DueDiligenceVerificationQueues : BaseEntity
    {
        public Status Status { get; set; } = Status.Pending;
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? DeniedAt { get; set; }
        public string? DeniedBy { get; set; }
        public string? DenialReason { get; set; }
        public Guid IdentificationId { get; set; }
        public EntityType EntityType { get; set; }
        public Identifications Identification { get; set; }
        public bool IsReDueDiligence { get; set; } = false;
    }
}