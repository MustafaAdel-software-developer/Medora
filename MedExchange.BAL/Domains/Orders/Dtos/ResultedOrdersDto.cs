namespace MedExchange.BAL.Domains.Orders.Dtos;
public record ResultedOrdersDto
{
    [JsonPropertyName("id")]
    public Guid OrderId { get; set; }
    public string OrderTotalCharged { get; set; }
    public string ServiceCharged { get; set; }
    public long OrderNumber { get; set; }
    public decimal ServiceFees { get; set; } 
    public string PracticeChargeCapacity { get; set; } 
}
