namespace MedExchange.Common.Enums
{
    public enum OrderStatus
    {
        PendingProviderApproval = 1,
        Denied = 2,
        PendingPayment = 3,
        CancelledByOrderingProvider = 4,
        PendingRenderApproval = 5,
        CancelledHoldByOrderProvider = 6,
        CancelledHoldByRenderProvider = 7,
        Ordered = 8,
        Scheduled = 9,
        Recalled = 10,
        Cancelled = 11,
        Resulted = 12,
        Completed = 13,
    }
}