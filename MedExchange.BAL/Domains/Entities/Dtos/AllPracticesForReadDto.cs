namespace MedExchange.BAL.Domains.Entities.Dtos;
public record AllPracticesForReadDto
{
    public List<PracticesForReadDto> Practices { get; set; }
    public int Count { get; set; }
}
