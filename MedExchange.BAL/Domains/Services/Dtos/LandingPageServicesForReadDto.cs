namespace MedExchange.BAL.Domains.Service.Dtos
{
    public record LandingPageServicesForReadDto
    {
        public List<LandingServicesForReadDto> Services { get; set; }
        public int Count { get; set; }
    }
}
