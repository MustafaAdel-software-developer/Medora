namespace MedExchange.Common.Entities
{
    public class BillableItems : BaseEntity
    {
        public BillableItems()
        {
            ServiceBillableItems = new HashSet<ServiceBillableItems>();
        }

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
        public Entity Entity { get; set; }
        public Guid EntityId { get; set; }
        public CptCodes CptCode { get; set; }
        public Guid? CptCodeId { get; set; }
        public ICollection<ServiceBillableItems> ServiceBillableItems { get; set; }
    }
}