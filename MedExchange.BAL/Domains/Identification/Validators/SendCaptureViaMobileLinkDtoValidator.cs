namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class SendCaptureViaMobileLinkDtoValidator : BaseDtoValidator<SendCaptureViaMobileLinkDto>
    {
        public SendCaptureViaMobileLinkDtoValidator()
        {
            RuleFor(dto => dto.PhoneNumber)
                .NotNull()
                .NotEmpty()
                .When(dto => dto.SendTo == LinkType.Sms);

            RuleFor(dto => dto.Email)
                .NotNull()
                .NotEmpty()
                .When(dto => dto.SendTo == LinkType.Email);

            RuleFor(dto => dto.SendTo)
                .NotNull()
                .NotEmpty();

            RuleFor(dto => dto.SessionId)
                .NotNull()
                .NotEmpty();
        }
    }
}
