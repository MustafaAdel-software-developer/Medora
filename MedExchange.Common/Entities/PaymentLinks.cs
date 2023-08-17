namespace MedExchange.Common.Entities
{
    public class PaymentLinks : BaseEntity
    {
        public PaymentLinks()
        {
            PaymentLinksProducts = new HashSet<PaymentLinksProducts>();
        }

        public string PaymentLink { get; set; }
        public string PaymentLinkId { get; set; }
        public string PaymentLinkKey { get; set; }
        public DateTime ExpiresAt { get; set; }
        public ICollection<PaymentLinksProducts> PaymentLinksProducts { get; set; }
        public StripeTransactions StripeTransactions { get; set; }
    }
}