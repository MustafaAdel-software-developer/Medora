namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrderReportDto
    {
        public long OrderTrackingNumber { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? RenderProviderName { get; set; }
        public string? StaffLoginName { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public int? Submitted { get; set; }
        public int? Approved { get; set; }
        public int? PendingResultsOrders { get; set; }
        public int? CompletedOrdersToday { get; set; }
    }
}