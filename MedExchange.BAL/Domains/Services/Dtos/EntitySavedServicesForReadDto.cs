namespace MedExchange.BAL.Domains.Service.Dtos;
public record EntitySavedServicesForReadDto : BaseDto
{
    public Guid Id { get; set; }
    [JsonIgnore]
    public Guid ServiceId { get; set; }
    [JsonIgnore]
    public Services Service { get; set; }
    public ServicesForReadDto ServiceData { get; set; }
    public string Name { get; set; }
}