namespace MedExchange.BAL.Domains.Entities.Dtos;
public record EntityResultedOrdersDto
{
    public Guid EntityId { get; set; }
    [JsonIgnore]
    public Guid? EntityImage { get; set; }
    public string PracticeName{ get; set; }
    public string ImageUrl { get; set; }
    public int NumberOfResultedOrders { get; set; }
    [JsonIgnore]
    public int Count { get; set; }
}
