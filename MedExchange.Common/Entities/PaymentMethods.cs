namespace MedExchange.Common.Entities
{
    public class PaymentMethods : BaseEntity
    {
        public PaymentMethods()
        {
            StripeTransactions = new HashSet<StripeTransactions>();
        }

        public string PaymentMethodId { get; set; }
        public Guid PaymentCustomerId { get; set; }

        public PaymentCustomers PaymentCustomers { get; set; }
        public ICollection<StripeTransactions> StripeTransactions { get; set; }
    }
}