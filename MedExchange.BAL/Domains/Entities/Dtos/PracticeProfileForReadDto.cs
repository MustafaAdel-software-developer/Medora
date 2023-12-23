namespace MedExchange.BAL.Domains.Entities.Dtos;
public class PracticeProfileForReadDto
{
    public string PracticeName { get; set; }
    public string PracticeImage { get; set; }
    public DateTime MemberSince { get; set; }
    public int NumbersOfServices { get; set; }
    public bool IsFavouritePractice { get; set; }
    public List<LocationForReadDto> PracticeLocations { get; set; }
    public List<EntityServicesForReadDto> PracticeServices { get; set; }
}