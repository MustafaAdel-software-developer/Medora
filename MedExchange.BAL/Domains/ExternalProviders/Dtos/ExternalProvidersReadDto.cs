namespace MedExchange.BAL.Domains.ExternalProviders.Dtos
{
    public record ExternalProvidersReadDto : BaseDto
    {
        public string Id { get; set; }
        public string NPI { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Source { get; set; } = "External";
    }
}