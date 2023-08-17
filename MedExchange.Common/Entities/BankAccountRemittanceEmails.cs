namespace MedExchange.Common.Entities
{
    public class BankAccountRemittanceEmails : BaseEntity
    {
        public string Email { get; set; }
        public Guid BankAccountInfoId { get; set; }
        public BankAccountInfos BankAccountInfos { get; set; }
    }
}