using MedExchange.ADP.Models.OutputDtos;

namespace MedExchange.ADP.Models.OutputDtos
{
    public record StripeCustomerFullData
    {
        public StripeCustomerData CustomerData { get; set; }
        public PaymentMethodData paymentMethodData { get; set; }
    }
}