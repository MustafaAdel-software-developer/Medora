namespace MedExchange.ADP.Models.OutputDtos
{
    public record StripeSearchData
    {
        public string Object { get; set; }
        public string Url { get; set; }
        public bool HasMore { get; set; }
    }
}