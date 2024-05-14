namespace MedExchange.BAL.Domains.Service.Dtos;
public record SavedServicesForReadDto
{
    public List<EntitySavedServicesForReadDto> SavedServices { get; set; }
    public int Count { get; set; }
}
