using Medora.ADP.Models.OutputDtos;

namespace Medora.ADP.Models.OutputDtos
{
    public record StripeCustomerFullData
    {
        public StripeCustomerData CustomerData { get; set; }
        public PaymentMethodData paymentMethodData { get; set; }
    }
}