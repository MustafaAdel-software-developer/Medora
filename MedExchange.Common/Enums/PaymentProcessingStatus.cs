namespace MedExchange.Common.Enums
{
    public enum PaymentProcessingStatus
    {
        Unpaid = 1,
        Expired = 2,
        Hold = 3,
        Captured = 4,
        PendingCancellation = 5,
        Cancelled = 6,
        PendingRefund = 7,
        Refunded = 8,
        Claim = 9,
        Completed = 10,
        Failed = 11,
    }
}