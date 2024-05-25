namespace MedExchange.BAL.Domains.ServiceLocation.Dtos;
public record ServicesBySatateForReadDto : BaseDto
{
    public ServicesBySatateForReadDto()
    {
        ServiceStates = new List<string>();
    }
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string EntityImage { get; set; }
    public string EntityName { get; set; }
    public string State { get; set; }
    [JsonIgnore]
    public Entity Entity { get; set; }
    [JsonIgnore]
    public Services Services { get; set; }
    [JsonIgnore]
    public Locations Locations { get; set; }
    public List<string> ServiceStates { get; set; }
}
