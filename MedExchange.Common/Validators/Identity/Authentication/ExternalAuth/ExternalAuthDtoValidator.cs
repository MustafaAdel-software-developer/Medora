namespace MedExchange.Common.Validators.Identity.Authentication.ExternalAuth
{
    public class ExternalAuthDtoValidator : BaseDtoValidator<ExternalAuthDto>
    {
        public ExternalAuthDtoValidator()
        {
            RuleFor(dto => dto.Provider)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Provider))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Provider));

            RuleFor(dto => dto.IdToken)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.IdToken))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.IdToken));
        }
    }
}