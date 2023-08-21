namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserPinCodeForEditDto : BaseDto
    {
        public Guid UserId { get; init; }
        public string OldPinCode { get; init; }
        public string NewPinCode { get; init; }
    }
}