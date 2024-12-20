namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Dtos
{
    public record PaymentProcessingLogsForReadDto : BaseDto
    {
        public string transactionId { get; set; }
        public PaymentProcessingStatus Status { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
    }
}