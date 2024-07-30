namespace MedExchange.BAL.Domains.BillableItem.Dtos
{
    public record BillableItemsForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public string Description { get; set; }
        public string Hcpcs { get; set; }
        public string? Mod1 { get; set; }
        public string? Mod2 { get; set; }
        public string? Mod3 { get; set; }
        public string? Mod4 { get; set; }
        public Classification Classification { get; set; }
        public AttributeType AttributeType { get; set; }
        public string AttributeTypeValue { get; set; }
        public decimal ChargeAmount { get; set; }
        public int DefaultUnits { get; set; }
        public CptCodesForReadDto? CptCode { get; set; }
        public bool IsEnabled { get; set; }
        public int Count { get; set; }
    }
}
