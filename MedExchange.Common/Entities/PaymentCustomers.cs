namespace MedExchange.Common.Entities
{
    public class PaymentCustomers : BaseEntity
    {
        public PaymentCustomers()
        {
            PaymentMethods = new HashSet<PaymentMethods>();
        }

        public string CustomerId { get; set; }
        public Guid EntityUsersId { get; set; }
        public EntityUsers EntityUsers { get; set; }
        public ICollection<PaymentMethods> PaymentMethods { get; set; }
    }
}