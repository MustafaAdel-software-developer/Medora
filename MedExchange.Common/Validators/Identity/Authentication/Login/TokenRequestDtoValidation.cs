namespace MedExchange.Common.Validators.Identity.Authentication.Login
{
    public class TokenRequestDtoValidation : BaseDtoValidator<TokenRequestDto>
    {
        public TokenRequestDtoValidation()
        {
            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .EmailAddress();

            RuleFor(dto => dto.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Password));
        }
    }
}