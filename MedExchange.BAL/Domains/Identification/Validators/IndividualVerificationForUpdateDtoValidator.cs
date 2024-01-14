namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class IndividualVerificationForUpdateDtoValidator:BaseDtoValidator<IndividualVerificationForUpdateDto>
    {
        public IndividualVerificationForUpdateDtoValidator()
        {
            RuleFor(dto => dto.Identification).SetValidator(new IdentificationForUpdateDtoValidator());
            RuleFor(dto => dto.PrimaryAddress).SetValidator(new AddressesForUpdateDtoValidator());
            RuleFor(dto => dto.NPIs.FirstOrDefault())
                .SetValidator(new NPIsForUpdateDtoValidator());
            RuleFor(dto => dto.MedicalLicenses)
                .ForEach(m => m.SetValidator(new MedicalLicenseForUpdateDtoValidator()));
            RuleFor(dto => dto.AssignTaxonomies)
                .ForEach(a => a.SetValidator(new AssignTaxonomiesForUpdateDtoValidator()));

            When(c => c.Identification.EntityId != Guid.Empty && !string.IsNullOrEmpty( c.TechnicalSupportEmail), () =>
            {
                RuleFor(c => c.TechnicalSupportEmail)
                .Cascade(CascadeMode.Stop)
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TechnicalSupportEmail))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TechnicalSupportEmail));

                RuleFor(c => c.TechnicalSupportPhoneNumber)
                .Cascade(CascadeMode.Stop)
                        .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                        .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
            });
        }
    }
}
