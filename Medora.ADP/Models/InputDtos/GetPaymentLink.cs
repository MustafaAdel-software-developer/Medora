namespace Medora.ADP.Models.InputDtos
{
    public record GetPaymentLink
    {
        public string PaymentLinkId { get; set; }
        public string PaymentIntentId { get; set; }

    }
}