namespace MedExchange.ADP.Models.OutputDtos
{
    public record StripeCustomerData
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Id { get; set; }
    }
}