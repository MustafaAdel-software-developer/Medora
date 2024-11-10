namespace MedExchange.ADP.Models.OutputDtos
{
    public record CustomerData
    {
        public string CustomerId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string phone { get; set; }
    }
}