namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class DueDiligenceDataForUpdateDtoValidator : BaseDtoValidator<DueDiligenceDataForUpdateDto>
    {
        public DueDiligenceDataForUpdateDtoValidator()
        {
            RuleFor(dto => dto.EntityData).SetValidator(new EntityForDetailedUpdateDtoValidator());

            When(dto => dto.EntityData.EntityType == EntityType.Group, () =>
            {
                RuleFor(dto => dto.Identification.TaxID)
                .Cascade(CascadeMode.Stop)
               .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
               .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
               .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);
            });

            When(dto => dto.EntityData.EntityType == EntityType.Individual, () =>
            {
                RuleFor(dto => dto.Identification.TaxID).Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
                    .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);
                RuleFor(dto => dto.HomePrimaryAddress).SetValidator(new AddressesForUpdateDtoValidator());
                RuleFor(dto => dto.MedicalLicenses)
             .ForEach(medicalLicensesDto =>
             {
                 medicalLicensesDto.SetValidator(new MedicalLicenseForUpdateDtoValidator());
             });
            });

            RuleFor(dto => dto.AssignTaxonomies)
               .ForEach(assignTaxonomyDto =>
               {
                   assignTaxonomyDto.SetValidator(new AssignTaxonomiesForUpdateDtoValidator());
               });

            RuleFor(dto => dto.NPIs)
                .ForEach(npisDto =>
                {
                    npisDto.SetValidator(new NPIsForUpdateDtoValidator());
                }).When(a=>a.NPIs is not null && a.NPIs.Count>0);
    
        }
    }
}