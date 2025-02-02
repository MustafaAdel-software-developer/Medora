namespace MedExchange.BAL.Domains.BankAccountInfo.Dtos;
/// <summary>
/// Data Transfer Object (DTO) for creating bank account information.
/// </summary>
public record BankAccountInfosForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the bank associated with the account.
    /// </summary>
    public string bankName { get; set; }

    /// <summary>
    /// Gets or sets the bank account number.
    /// </summary>
    public long bankAccountNumber { get; set; }

    /// <summary>
    /// Gets or sets the confirmation of the routing number for validation.
    /// </summary>
    public long confirmBankAccountNumber { get; set; }

    /// <summary>
    /// Gets or sets the routing number for the bank account.
    /// </summary>
    public long routingNumber { get; set; }

    /// <summary>
    /// Gets or sets the name of the account owner.
    /// </summary>
    public string accountOwnerName { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the associated entity.
    /// </summary>
    public Guid entityId { get; set; }
    public bool isDefault { get; set; }
    public List<string> remittanceEmails { get; set; }
}