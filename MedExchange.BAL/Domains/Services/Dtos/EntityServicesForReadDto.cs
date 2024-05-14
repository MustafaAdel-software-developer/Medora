namespace MedExchange.BAL.Domains.Service.Dtos;
public record EntityServicesForReadDto : BaseDto
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string ServiceJson { get; set; }
    public string Name { get; set; }
    public ServiceType ServiceType { get; set; }
    public string Description { get; set; }
    public decimal? MinFees { get; set; }
    public bool IsPublished { get; set; }
    public bool IsTemplate { get; set; }
    public bool InternalOnly { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsEnabled { get; set; }
    public bool IsSavedService { get; set; }
    public int Count { get; set; }
    public List<ServiceCapabilitiesForReadDto> Capabilities { get; set; } = new();
}
