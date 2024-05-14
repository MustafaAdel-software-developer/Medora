namespace MedExchange.BAL.Domains.Service.Dtos;
public record ServiceLocationsForCreateDto : BaseDto
{
    public Guid ServiceId { get; set; }
    public List<Guid> LocationId { get; set; }
}