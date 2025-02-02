namespace MedExchange.BAL.Domains.BankAccountInfo.Dtos;
/// <summary>
/// Data Transfer Object (DTO) for updating bank account information.
/// </summary>
public record BankAccountInfosForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the bank associated with the account.
    /// </summary>
    public string bankName { get; set; }

    /// <summary>
    /// Gets or sets the updated bank account number.
    /// </summary>
    public long bankAccountNumber { get; set; }

    /// <summary>
    /// Gets or sets the confirmation of the bank account number for validation.
    /// </summary>
    public long confirmBankAccountNumber { get; set; }
    /// <summary>
    /// Gets or sets the updated routing number for the bank account.
    /// </summary>
    public long routingNumber { get; set; }

    /// <summary>
    /// Gets or sets the updated name of the account owner.
    /// </summary>
    public string accountOwnerName { get; set; }

    /// <summary>
    /// Gets or sets a boolean value indicating whether this account is the default one.
    /// </summary>
    public bool isDefault { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for the associated entity.
    /// </summary>
    public Guid entityId { get; set; }

    public List<string> remittanceEmails { get; set; }
}