public record ServicesForReadDto : BaseDto
{
    public ServicesForReadDto()
    {
        ServiceStates = new HashSet<string>();
    }
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public Guid? EntityImageId { get; set; }
    public string Name { get; set; }
    public ServiceType ServiceType { get; set; }
    public string Description { get; set; }
    public string EntityImage { get; set; }
    public decimal MinFees { get; set; }
    public decimal Fees { get; set; }
    public string EntityName { get; set; }
    public string DoingBusinessAsName { get; set; }
    public List<Guid> LocationIds { get; set; }
    public List <ServiceCapabilitiesForReadDto> Capabilities { get; set; }

    public bool InternalOnly { get; set; }
    [JsonIgnore]
    public Entity Entity { get; set; }
    public HashSet<string> ServiceStates { get; set; }
    [JsonIgnore]
    public DateTime CreatedAt { get; set; }
    public bool IsSavedService { get; set; }
    [JsonIgnore]
    public Locations Locations { get; set; }
    [JsonIgnore]
    public Services Services { get; set; }
}