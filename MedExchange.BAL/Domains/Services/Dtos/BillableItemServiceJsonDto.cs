namespace MedExchange.BAL.Domains.Service.Dtos
{
    public record BillableItemServiceJsonDto
    {
        public Guid id { get; set; }
        public string shortDescription { get; set; }
        public string longDescription { get; set; }
        public string description { get; set; }
        public string hcpcs { get; set; }
        public string? mod1 { get; set; }
        public string? mod2 { get; set; }
        public string? mod3 { get; set; }
        public string? mod4 { get; set; }
        public decimal chargeAmount { get; set; }
        public AttributeType attributeType { get; set; }
        public string? attributeTypeValue { get; set; }
        public int defaultUnits { get; set; }
        public CptCodesForReadDto cptCode { get; set; }
        public bool isEnabled { get; set; }
        [JsonIgnore]
        public int index { get; set; }
        public int units { get; set; }
        public int changeInUnit { get; set; }
    }
}
