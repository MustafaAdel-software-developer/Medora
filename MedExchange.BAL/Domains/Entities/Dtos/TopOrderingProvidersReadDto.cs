namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public class TopOrderingProvidersReadDto
    {
        public string OrderProviderImage { get; set; }
        public string OrderProviderName { get; set; }
        public string OrderPracticeName { get; set; }
        public DateTime LastOrderDate { get; set; }
        public int OrdersCount { get; set; }
    }
}