namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class IdentificationForCreateDtoValidator : BaseDtoValidator<IdentificationForCreateDto>
    {
        public IdentificationForCreateDtoValidator()
        {
            RuleFor(c => c.TaxID)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
                    .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);
        }
    }
}