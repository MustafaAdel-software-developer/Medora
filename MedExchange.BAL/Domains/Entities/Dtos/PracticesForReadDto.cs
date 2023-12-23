namespace MedExchange.BAL.Domains.Entities.Dtos;
public record PracticesForReadDto : BaseDto
{
    public Guid PracticeId { get; set; }
    [JsonIgnore]
    public Guid EntityPrincipalAddressId { get; set; }
    public string Name { get; set; }
    [JsonIgnore]
    public Guid? PracticeImageId { get; set; }
    public string PracticeImage { get; set; }
    public DateTime MemberSince { get; set; }
    public string Description { get; set; }
    public int NumberOfServices { get; set; }
    public AddressesForReadDto PracticePrincipalAddress { get; set; }
    public string PracticeState { get; set; }
    public bool IsFavouritePractice { get; set; }
}
