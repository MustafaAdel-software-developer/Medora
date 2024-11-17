namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    public record PaymentLinkDataForAdapter : PaymentLinkData
    {
        public string SuccessUrl { get; set; }
    }
}