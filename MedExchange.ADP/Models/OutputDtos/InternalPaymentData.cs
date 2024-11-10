namespace MedExchange.ADP.Models.OutputDtos
{
    public class InternalPaymentData
    {
        public string CustomerId { get; set; }
        public string ReceiptEmail { get; set; }
        public string Description { get; set; }
        public string Currency { get; set; }
        public long Amount { get; set; }
        public string id { get; set; }
        public string captureMethod { get; set; }
    }
}