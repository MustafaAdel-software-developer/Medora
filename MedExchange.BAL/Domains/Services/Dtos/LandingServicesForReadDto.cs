namespace MedExchange.BAL.Domains.Service.Dtos
{
    public record LandingServicesForReadDto : BaseDto
    {
        public LandingServicesForReadDto()
        {
            ServiceStates = new List<string>();
        }
        public Guid Id { get; set; }
        public Guid EntityId { get; set; }
        public string Name { get; set; }
        public ServiceType ServiceType { get; set; }
        public string Description { get; set; }
        public string EntityImage { get; set; }
        public string EntityName { get; set; }
        [JsonIgnore]
        public Entity Entity { get; set; }
        [JsonIgnore]
        public Services Services { get; set; }
        public List<string> ServiceStates { get; set; }
        public decimal MinFees { get; set; }
    }
}
