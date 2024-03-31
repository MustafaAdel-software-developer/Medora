namespace MedExchange.BAL.Domains.EntitySettings.Validators
{
    public class EntitySettingsForCreateOrUpdateDtoValidator : BaseDtoValidator<GlobalPracticeLimitForCreateOrUpdateDto>
    {
        public EntitySettingsForCreateOrUpdateDtoValidator()
        {
            RuleFor(dto => dto.MinimumAge)
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.MinimumAge))
                .GreaterThan(0)
                .When(dto => dto.HasMinimumAge);

            RuleFor(dto => dto.MaximumAge)
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.MaximumAge))
                .GreaterThan(0)
                .When(dto => dto.HasMaximumAge);

        }
    }
}