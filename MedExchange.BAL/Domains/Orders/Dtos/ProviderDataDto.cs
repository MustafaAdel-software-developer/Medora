namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record ProviderDataDto
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string ProviderNpi { get; set; }
    }
}