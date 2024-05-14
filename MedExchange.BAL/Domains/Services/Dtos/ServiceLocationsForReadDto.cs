namespace MedExchange.BAL.Domains.Service.Dtos;
public record ServiceLocationsForReadDto : BaseDto
{
    public Guid ServiceLocationId { get; set; }
    public string Name { get; set; }
    public AddressesForReadDto Address { get; set; }
}