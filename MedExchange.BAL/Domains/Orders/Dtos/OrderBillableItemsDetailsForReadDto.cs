namespace MedExchange.BAL.Domains.Orders.Dtos;
public record OrderBillableItemsDetailsForReadDto
{
    public OrderBillableItemsDetailsForReadDto()
    {
        OrderBillableItems = new List<OrderBillableItemsForReadDto>();
    }

    public List<OrderBillableItemsForReadDto> OrderBillableItems { get; set; }
    public long OrderTrackingNumber { get; set; }
    public TechnicalSupportReadDto TechnicalSupport { get; set; } = new TechnicalSupportReadDto();
    public bool HasNonRefundableItems { get; set; } = false;
}
