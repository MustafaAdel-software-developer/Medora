namespace MedExchange.Common.Helpers
{
    public static class PaymentProcessingLogTypes
    {
        public const string Unpaid = null;
        public const string Capture = "Payment";
        public const string Expired = null;
        public const string Hold = "Payment";
        public const string PendingCancellation = "Payment";
        public const string Cancelled = "Payment";
        public const string PendingRefund = "Payment";
        public const string Refunded = "Payment";
        public const string Claim = "Claim";
        public const string Completed = "Remit";
        public const string Failed = "Failed";
    }
}