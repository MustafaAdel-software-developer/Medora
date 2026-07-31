namespace Medora.Common.Dtos.UsersDtos
{
    public record UserPrivacyForUpdateDto : BaseDto
    {
        public bool ReceiveSmsMessages { get; set; }
    }
}