namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record ExistingOnFileOrderData
    {
        public string Id { get; set; }
        public string NPI { get; set; }
        public string FullName { get; set; }
        public DateTime ExistingOrderDate { get; set; }
        public string? ExistingOrderReferenceIdentifier { get; set; }
    }
}
