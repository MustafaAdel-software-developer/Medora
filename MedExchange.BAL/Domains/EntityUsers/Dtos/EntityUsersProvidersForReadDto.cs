namespace MedExchange.BAL.Domains.EntityUser.Dtos;
public record EntityUsersProvidersForReadDto : BaseDto
{
    public string Id { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string FullName { get; set; }
    public string UserImage { get; set; }
    public Guid EntityUserId { get; set; }
    public string Npi { get; set; }
    public DateTime DateOfBirth { get; set; }
}