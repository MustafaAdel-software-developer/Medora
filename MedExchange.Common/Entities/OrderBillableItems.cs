namespace MedExchange.Common.Entities;
public class OrderBillableItems : BaseEntity
{
    public Guid OrderId { get; set; }
    public Orders Order { get; set; }
    public Guid BillableItemHistoryId { get; set; }
    public BillableItemsHistory BillableItemHistory { get; set; }
    public int BillableItemUnits { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal UnitCharged { get; set; }
}
