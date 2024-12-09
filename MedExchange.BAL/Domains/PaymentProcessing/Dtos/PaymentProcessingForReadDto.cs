namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    public record PaymentProcessingForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string? TransactionId { get; set; }
        public PaymentProcessingStatus Status { get; set; }
        public Guid OrderId { get; set; }
    }
}