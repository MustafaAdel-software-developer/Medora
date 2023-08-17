namespace MedExchange.Common.Entities
{
    public class PaymentProcessingLogs : BaseEntity
    {
        public PaymentProcessing PaymentProcessing { get; set; }
        public Guid PaymentProcessingId { get; set; }
        public PaymentProcessingStatus Status { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }
    }
}