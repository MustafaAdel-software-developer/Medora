namespace MedExchange.BAL.Domains.BankAccountInfo.Dtos;
public record BankAccountInfosForReadDto : BaseDto
{
    public Guid Id { get; set; }
    [JsonIgnore]
    public Guid EntityId { get; set; }
    public string BankName { get; set; }
    public string BankAccountNumber { get; set; }
    public string RoutingNumber { get; set; }
    public string AccountOwnerName { get; set; }
    public bool IsDefault { get; set; }
    public List<string> RemittanceEmails { get; set; }
}