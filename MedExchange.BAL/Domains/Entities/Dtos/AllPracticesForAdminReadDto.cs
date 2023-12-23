namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record AllPracticesForAdminReadDto : BaseDto
    {
        [JsonPropertyName("entityId")]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Status? Status { get; set; }
        public string PracticeImage { get; set; }
        public string OwnerName { get; set; }
        public decimal Fees { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsHidden { get; set; }
        public int Count { get; set; }
        public decimal ServiceChargeCapacity { get; set; }
        public decimal InternalPracticeFees { get; set; }
        public decimal SupplyFees { get; set; }
        public Guid DueDiligenceId { get; set; }
    }
}