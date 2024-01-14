namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class AssignDueDiligenceForCreateDtoValidator : BaseDtoValidator<AssignDueDiligenceForCreateDto>
    {
        public AssignDueDiligenceForCreateDtoValidator(IIdentificationUnitOfWork identificationUnitOfWork)
        {
            RuleFor(c => c.IdentifierId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.IdentifierId))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.IdentifierId));

            RuleFor(dto => dto.AssignTaxonomies)
                .ForEach(assignTaxonomyDto =>
                {
                    assignTaxonomyDto.SetValidator(new AssignTaxonomiesForCreateDtoValidator());
                });

            RuleFor(dto => dto.NPIs)
                .ForEach(npisDto =>
                {
                    npisDto.SetValidator(new NPIsForCreateDtoValidator());
                }).When(a=>a.NPIs is not null && a.NPIs.Count > 0);

            RuleFor(dto => dto.MedicalLicenses)
                .ForEach(medicalLicensesDto =>
                {
                    medicalLicensesDto.SetValidator(new MedicalLicenseForCreateDtoValidator());
                });
            When(c => c.EntityType == EntityType.Group, () =>
            {
                RuleFor(c => c.TaxID)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
                    .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);


            });
        }
    }
}