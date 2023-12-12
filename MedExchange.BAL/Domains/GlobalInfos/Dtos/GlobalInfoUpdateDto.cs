namespace MedExchange.BAL.Domains.GlobalInfos.Dtos
{
    public record GlobalInfoUpdateDto:BaseDto
    {
        public string SupportEmail { get; set; }
        public string LegalEmail { get; set; }
        public string SupportUrl { get; set; }
        public string TechnicalSupportPhoneNumber { get; set; }
        public string CustomerAdvocacyPhoneNumber { get; set; }
        public string LegalPhoneNumber { get; set; }
        public string PracticeNoticeEmail { get; set; }
        public string PatientNoticeEmail { get; set; }
        public AddressesForUpdateDto MedExchangeCorporateAddress { get; set; }
    }
}
