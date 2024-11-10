namespace MedExchange.ADP.Models.OutputDtos
{
    public record PaymentMethodDataWithCard
    {
        public PaymentMethodCardData Card { get; set; }
        public PaymentMethodData PaymentMethod { get; set; }
    }
}