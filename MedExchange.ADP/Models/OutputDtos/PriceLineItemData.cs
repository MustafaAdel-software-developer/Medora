namespace MedExchange.ADP.Models.OutputDtos
{
    public record PriceLineItemData
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public long Quantity { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Type { get; set; }
    }
}