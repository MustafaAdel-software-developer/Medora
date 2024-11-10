namespace MedExchange.ADP.Models.OutputDtos
{
    public record LineItemData
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public long Quantity { get; set; }
        public PriceLineItemData PriceLineItem { get; set; }

    }
}