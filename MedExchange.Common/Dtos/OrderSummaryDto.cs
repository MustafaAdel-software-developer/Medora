
namespace MedExchange.Common.Dtos
{
    public record OrderSummaryDto
    {
        public int Submitted { get; set; }
        public int Approved { get; set; }
        public int PendingResultsOrders { get; set; }
        public int CompletedOrdersToday { get; set; }

    }
}
