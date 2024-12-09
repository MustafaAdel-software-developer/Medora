namespace MedExchange.BAL.Domains.PaymentProcessing.Dtos
{
    public record RemittanceAdivePdfInitialDto
    {

        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid EntityId { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? CompletedTransactionDate { get; set; }
        public string? StripeTransactionIntentId { get; set; }
        public string EntityName { get; set; }
        public Addresses EntityPrincipalAddress { get; set; }
        public string TaxId { get; set; }
        public List<string> Npis { get; set; }
        public string EncryptedPatientName { get; set; }
        public string EncryptedPatientPhoneNumber { get; set; }
        public string? AccountEncounterIdentifier { get; set; }
        public long OrderTrackingNumber { get; set; }
        public decimal ServiceCharge { get; set; }
        public List<RemittanceAdiveBillableItemInitialDto> BillableItems { get; set; }
    }

    public record RemittanceAdiveBillableItemInitialDto
    {
        public string Hcpcs { get; set; }
        public string Mod1 { get; set; }
        public string Mod2 { get; set; }
        public string Mod3 { get; set; }
        public string Mod4 { get; set; }
        public int Units { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
