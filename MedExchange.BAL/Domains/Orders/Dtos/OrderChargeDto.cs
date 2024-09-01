namespace MedExchange.BAL.Domains.Orders.Dtos;
public record OrderChargeDto
{
    public Guid Id { get; set; }
    public long OrderNumber { get; set; }
    public decimal Charge { get; set; }
    public decimal ServiceFees { get; set; }
    public decimal SupplyFees { get; set; }
    public decimal ServiceCharge { get; set; }
    public decimal PracticeChargeCapacity{ get; set; }
}
