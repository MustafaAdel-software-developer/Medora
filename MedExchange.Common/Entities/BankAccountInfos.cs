namespace MedExchange.Common.Entities
{
    public class BankAccountInfos : BaseEntity
    {
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public string RoutingNumber { get; set; }
        public string AccountOwnerName { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsDefault { get; set; } = false;
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public ICollection<PaymentProcessing> PaymentProcessings { get; set; } = new HashSet<PaymentProcessing>();
        public ICollection<BankAccountRemittanceEmails> RemittanceEmails { get; set; } = new List<BankAccountRemittanceEmails>();
    }
}