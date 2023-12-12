namespace MedExchange.BAL.Domains.GlobalInfos.Dtos
{
    public record GlobalInfoReadDto:BaseDto
    {
        public string SupportEmail { get; set; }
        public string LegalEmail { get; set; }
        public string SupportUrl { get; set; }
        public string TechnicalSupportPhoneNumber { get; set; }
        public string CustomerAdvocacyPhoneNumber { get; set; }
        public string LegalPhoneNumber { get; set; }
        public string PracticeNoticeEmail { get; set; }
        public string PatientNoticeEmail { get; set; }
        public AddressesForReadDto MedExchangeCorporateAddress { get; set; }
    }
}
