namespace MedExchange.BAL.Domains.Identification.Validators;

public class IndividualVerificationForCreateDtoValidator : BaseDtoValidator<IndividualVerificationForCreateDto>
{
    public IndividualVerificationForCreateDtoValidator()
    {
        RuleFor(dto => dto.Identification).SetValidator(new IdentificationForCreateDtoValidator());
        RuleFor(dto => dto.PrimaryAddress).SetValidator(new AddressesForCreateDtoValidator());
        RuleFor(dto => dto.NPIs.FirstOrDefault()).SetValidator(new NPIsForCreateDtoValidator());
        RuleFor(dto => dto.MedicalLicenses)
            .ForEach(m => m.SetValidator(new MedicalLicenseForCreateDtoValidator()));
        RuleFor(dto => dto.AssignTaxonomies)
            .ForEach(a => a.SetValidator(new AssignTaxonomiesForCreateDtoValidator()));
    }
}