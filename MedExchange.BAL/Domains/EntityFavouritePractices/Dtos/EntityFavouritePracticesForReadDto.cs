namespace MedExchange.BAL.Domains.EntityFavouritePractice.Dtos;
public record EntityFavouritePracticesForReadDto : BaseDto
{
    public Guid PracticeId { get; set; }
    [JsonIgnore]
    public Guid EntityPrincipalAddressId { get; set; }
    public string Name { get; set; }
    [JsonIgnore]
    public Guid? FavouritePracticeImageId { get; set; }
    public string PracticeImage { get; set; }
    public DateTime MemberSince { get; set; }
    public string Description { get; set; }
    public int NumberOfServices { get; set; }
    public AddressesForReadDto PracticePrincipalAddress { get; set; }
}