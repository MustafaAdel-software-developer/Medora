namespace MedExchange.BAL.Domains.DueDiligence.Validators
{
    public class DueDiligenceForUpdateDtoValidator : BaseDtoValidator<DueDiligenceForUpdateDto>
    {
        public DueDiligenceForUpdateDtoValidator()
        {
            RuleFor(dto => dto.Status)
               .NotEmpty()
               .NotNull()
               .IsInEnum();

            RuleFor(dto => dto.DenialReason).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.DenialReason))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.DenialReason))
                .When(dto=>dto.Status==Status.Denied);
        }
    }
}
