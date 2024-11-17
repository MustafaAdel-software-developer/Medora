namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    public record OrderPaymentLinkDataReadDto
    {
        public string PatientName { get; set; }
        public string PatientEmail { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string PaymentLink {  get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
