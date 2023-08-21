namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserPinCodeForCreateDto : BaseDto
    {
        public string PinCode { get; set; }
        public string ConfirmPinCode { get; set; }
        public string RefreshToken { get; set; }
    }
}