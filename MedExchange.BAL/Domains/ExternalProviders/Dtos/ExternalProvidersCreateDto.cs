namespace MedExchange.BAL.Domains.ExternalProviders.Dtos
{
    public record ExternalProvidersCreateDto : BaseDto
    {
        public string NPI { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
    }
}