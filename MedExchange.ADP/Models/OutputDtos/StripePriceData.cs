namespace MedExchange.ADP.Models.OutputDtos
{
    public record StripePriceData
    {
        public string Id { get; set; }
        public string Currency { get; set; }
        public string Product { get; set; }
        public string Type { get; set; }
        public long UnitAmount { get; set; }
    }
}