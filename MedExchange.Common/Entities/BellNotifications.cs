namespace MedExchange.Common.Entities;
public class BellNotifications : BaseEntity
{
    public bool IsRead { get; set; } = false;
    public Guid OrderId { get; set; }
    public Orders Order { get; set; }
}
