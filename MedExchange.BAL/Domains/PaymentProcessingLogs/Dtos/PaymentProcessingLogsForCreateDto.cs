namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Dtos
{
    public record PaymentProcessingLogsForCreateDto : BaseDto
    {
        public Guid PaymentProcessingId { get; set; }
        public PaymentProcessingStatus Status { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
    }
}