namespace MedExchange.BAL.Domains.ServiceCapabilities.Dtos
{
    public record ServiceCapabilitiesForUpdateDto : BaseDto
    {
        public string Title { get; set; }
        public string? TagTitle { get; set; }
        public string? Description { get; set; }
        public bool IsApplyForAllLocations { get; set; }
        public List<string> Categories { get; set; } = new(); 
        public List<Guid> Locations { get; set; } = new();
    }
}
