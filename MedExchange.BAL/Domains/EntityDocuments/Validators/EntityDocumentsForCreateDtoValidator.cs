namespace MedExchange.BAL.Domains.EntityDocument.Validators
{
    public class EntityDocumentsForCreateDtoValidator : BaseDtoValidator<EntityDocumentsForCreateDto>
    {
        public EntityDocumentsForCreateDtoValidator()
        {
            RuleFor(c => c.Document).SetValidator(new FileUploadDtoValidator());
            
            RuleFor(c => c.DocumentTitle).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.DocumentTitle))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.DocumentTitle));

            RuleFor(c => c.InternalDescription).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.InternalDescription))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.InternalDescription))
                .MinimumLength(5).WithMessage(ValidationMessages.MinimumLength(5));

            RuleFor(c => c.ExternalDescription).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ExternalDescription))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ExternalDescription))
                .MinimumLength(5).WithMessage(ValidationMessages.MinimumLength(5));

            RuleFor(c => c.DocLanguageCustom)
                .MaximumLength(25)
                .When(c => c.DocLanguageId == null)
                .WithMessage(ValidationMessages.MaximumLength(25));
        }
    }
}
