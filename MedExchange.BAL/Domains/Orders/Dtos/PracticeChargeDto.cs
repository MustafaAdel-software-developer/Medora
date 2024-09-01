namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record PracticeChargeDto
    {
        public Guid OrderedEntityId { get; set; }
        public decimal ServiceChargeCapacity { get; set; }
        public decimal Fees { get; set; }
        public decimal SupplyFees { get; set; }
        public double BillableItemsDefaultFees { get; set; }
        public decimal MinFees { get; set; }
    }
}