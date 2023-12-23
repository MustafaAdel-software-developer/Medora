namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public class DashboardCardsReadDto
    {
        public int NewOrdersCount { get; set; }
        public int ResultedOrdersCount { get; set; }
        public int InProgressOrdersCount { get; set; }
        public int MaxOrdersQuantity { get; set; }
        public decimal Revenue { get; set; }
    }
}