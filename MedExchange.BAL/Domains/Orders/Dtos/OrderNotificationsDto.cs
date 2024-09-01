namespace MedExchange.BAL.Domains.Orders.Dtos;
public class OrderNotificationsDto
{
    public Guid OrderNotificationId { get; set; }
    public long OrderTrackingNumber { get; set; }
    public OrderStatus Status { get; set; }
    public string OfferedBy { get; set; }
}
