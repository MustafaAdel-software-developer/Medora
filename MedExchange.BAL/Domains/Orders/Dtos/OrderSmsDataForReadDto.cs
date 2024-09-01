namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrderSmsDataForReadDto
    {
        public Guid OrderId { get; set; }
        public string ProviderName { get; set; }
        public string NurseName { get; set; }
        public long OrderTrackingNumber { get; set; }
        public string ProviderPracticeName { get; set; }
        public string ServiceName { get; set; }
        public string AcceptCallBackUrl { get; set; }
        public string DenyCallBackUrl { get; set; }
        public List<object> BillableItems { get; set; }
        public string PatientName { get; set; }
    }
}