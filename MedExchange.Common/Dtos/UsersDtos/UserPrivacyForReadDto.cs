namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserPrivacyForReadDto
    {
        public bool ReceiveSmsMessages { get; set; }
    }
}