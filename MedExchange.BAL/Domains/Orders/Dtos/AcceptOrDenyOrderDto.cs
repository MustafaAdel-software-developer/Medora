namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record AcceptOrDenyOrderDto
    {
        public Guid OrderId { get; set; }
        public string ProviderAction { get; set; } = string.Empty;
        public Guid LinkId { get; set; }
        public string ProviderPin { get; set; }
    }
}
