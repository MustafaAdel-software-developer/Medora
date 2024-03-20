namespace MedExchange.BAL.Domains.ExternalProvider.Validators
{
    public class ExternalProvidersCreateDtoValidator : BaseDtoValidator<ExternalProvidersCreateDto>
    {
        public ExternalProvidersCreateDtoValidator()
        {
            RuleFor(e => e.NPI)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.NPINumber))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.NPINumber))
            .Matches(@"^\d{10}$").WithMessage(ValidationMessages.PleaseEnterAValidNPI);

            RuleFor(e => e.FirstName)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FirstName))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.FirstName));

            RuleFor(e => e.LastName)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LastName))
                .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.LastName));
        }
    }
}
