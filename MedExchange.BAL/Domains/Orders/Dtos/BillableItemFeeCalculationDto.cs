namespace MedExchange.BAL.Domains.Orders.Dtos;
public record BillableItemFeeCalculationDto
{
    public Service.Dtos.BillableItem Item { get; set; }
    public decimal OriginalFeeRate { get; set; }
    public decimal OriginalFeeAmount { get; set; }
    public decimal AdjustedFeeAmount { get; set; }
    public decimal AdjustedFeeRate { get; set; }
    public Guid? BillableItemHistoryId { get; set; }
}
