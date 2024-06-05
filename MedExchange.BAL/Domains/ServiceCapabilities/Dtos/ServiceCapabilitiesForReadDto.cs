namespace MedExchange.BAL.Domains.ServiceCapabilities.Dtos
{
    public record ServiceCapabilitiesForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? TagTitle { get; set; }
        public string? Description { get; set; }
        public bool IsApplyForAllLocations { get; set; }
        public bool IsEnabled { get; set; }
        public Guid EntityId { get; set; }
        public List<string> Categories { get; set; } = new();
        public List<Guid> Locations { get; set; } = new();
    }
}
