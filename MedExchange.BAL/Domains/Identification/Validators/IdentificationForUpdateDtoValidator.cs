namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class IdentificationForUpdateDtoValidator : BaseDtoValidator<IdentificationForUpdateDto>
    {
        public IdentificationForUpdateDtoValidator()
        {
            RuleFor(c => c.ModelType).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ModelType))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ModelType));
            RuleFor(c => c.TaxID)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
                    .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);
            RuleFor(c => c.ApplicationUserId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ApplicationUserId))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ApplicationUserId));

            RuleFor(c => c.EntityId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
            //RuleFor(dto => dto.IdentityImageFile)
            //    .SetValidator(new FileUploadDtoValidator());
            //RuleFor(dto => dto.SelfieImageFile)
            //    .SetValidator(new FileUploadDtoValidator());
        }
    }
}