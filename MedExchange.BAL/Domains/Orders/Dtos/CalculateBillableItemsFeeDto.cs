namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record CalculateBillableItemsFeeDto
    {
        public List<Service.Dtos.BillableItem> BillableItems { get; set; }
        public Guid ServiceEntityId { get; set; }
        public Guid OrderedEntityId { get; set; }
    }
}
