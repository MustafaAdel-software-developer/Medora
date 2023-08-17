namespace MedExchange.Common.Entities
{
    public class BillableItemsHistory : BaseEntity
    {
        public Guid BillableItemId { get; set; } // FK to original BillableItems
        public string ShortDescription { get; set; }
        public string? LongDescription { get; set; }
        public string Description { get; set; }
        public string Hcpcs { get; set; }
        public string? Mod1 { get; set; }
        public string? Mod2 { get; set; }
        public string? Mod3 { get; set; }
        public string? Mod4 { get; set; }
        public AttributeType AttributeType { get; set; }
        public string? AttributeTypeValue { get; set; }
        public decimal ChargeAmount { get; set; }
        public Classification Classification { get; set; }
        public int DefaultUnits { get; set; } = 1;
        public Guid EntityId { get; set; }
        public Guid? CptCodeId { get; set; }
        public bool IsCurrent { get; set; } = true;
        // Navigation
        public BillableItems BillableItem { get; set; }
        public ICollection<OrderBillableItems> OrderBillableItems { get; set; }
    }
}
