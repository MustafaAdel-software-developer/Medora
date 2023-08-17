namespace MedExchange.Common.Entities
{
    public class ServiceBillableItems:BaseEntity
    {
        public Guid ServiceId { get; set; }
        public Services Services { get; set; }
        public Guid BillableItemId { get; set; }
        public BillableItems BillableItems { get; set; }
        public bool IsDefault { get; set; } = true;
    }
}
