namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class SendIdentityDocumentsLinkDtoValidator : AbstractValidator<SendIdentityDocumentsLinkDto>
    {
        public SendIdentityDocumentsLinkDtoValidator()
        {
            RuleFor(dto => dto.UserEmail)
           .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EmailAddress));

            RuleFor(dto => dto.UserId)
           .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ApplicationUserId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ApplicationUserId));

            RuleFor(dto => dto.IdentifierId)
          .Cascade(CascadeMode.Stop)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.IdentifierId))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.IdentifierId));
        }
    }
}
