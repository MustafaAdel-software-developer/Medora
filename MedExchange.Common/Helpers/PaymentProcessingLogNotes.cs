namespace MedExchange.Common.Helpers
{
    public static class PaymentProcessingLogNotes
    {
        public const string Unpaid = "Payment link generated but not yet paid";
        public const string Expired = "Payment link has expired";
        public const string Hold = "Patient has paid money on hold until the rendering provider approves or denies the order";
        public const string Captured = "Rendering provider has approved the order";
        public const string PendingCancellation = "The payment is pending a cancellation.";
        public const string Cancelled = "Patient has cancelled the order or the rendering provider has rejected it";
        public const string PendingRefund = "The payment is pending a refund.";
        public const string Refunded = "The patient has received a refund reference number for the payment.";
        public const string Claim = "The order has been marked as completed";
        public const string Completed = "Rendering provider has received payment for the service";
    }
}