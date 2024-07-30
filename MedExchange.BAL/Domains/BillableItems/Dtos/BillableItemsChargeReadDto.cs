namespace MedExchange.BAL.Domains.BillableItem.Dtos
{
    public record BillableItemsChargeReadDto:BaseDto
    {
        public Guid Id { get; set; }
        public decimal ChargeAmount { get; set; }
        public int DefaultUnits { get; set; }
    }
}
