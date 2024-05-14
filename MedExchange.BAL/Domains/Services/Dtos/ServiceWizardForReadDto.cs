namespace MedExchange.BAL.Domains.Service.Dtos;
public record ServiceWizardForReadDto
{
    public string ServiceJson { get; set; }
    public decimal Fees { get; set; }
    public decimal SupplyFees { get; set; }
    public double BillableItemsDefaultFees { get; set; }
    public ServiceType ServiceType { get; set; }
    public bool SendCheckInPass { get; set; }
    public bool InternalOnly { get; set; }
    public Guid EntityId { get; set; }
    public decimal ServiceChargeCapacity { get; set; }
    [JsonIgnore]
    public decimal InternalServiceChargeCapacity { get; set; }
    [JsonIgnore]
    public decimal InternalPracticeFees { get; set; }
    public GlobalPracticeLimitForReadDto EntitySettings { get; set; }
}