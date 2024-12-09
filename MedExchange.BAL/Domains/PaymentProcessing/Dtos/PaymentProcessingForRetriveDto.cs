namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    public record PaymentProcessingForRetriveDto
    {
        public string IntnetId { get; set; }
        public Common.Entities.PaymentProcessing PaymentProcessing { get; set; }
        public Guid? PaymentLinkId { get; set; }
    }
}