namespace MedExchange.ADP.Models.OutputDtos
{
    public record StripeProductData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string Description { get; set; }
        public string DefaultPrice { get; set; }
    }
}