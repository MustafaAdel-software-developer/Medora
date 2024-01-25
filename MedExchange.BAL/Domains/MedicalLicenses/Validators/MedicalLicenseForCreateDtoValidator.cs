public class MedicalLicenseForCreateDtoValidator : BaseDtoValidator<MedicalLicenseForCreateDto>
{
    public MedicalLicenseForCreateDtoValidator()
    {
        RuleFor(c => c.StateId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.StateId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.StateId));

        RuleFor(c => c.LicenseNumber).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LicenseNumber))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.LicenseNumber));
    }
}