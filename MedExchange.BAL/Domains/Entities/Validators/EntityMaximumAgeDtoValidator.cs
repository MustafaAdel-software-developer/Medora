namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class EntityMaximumAgeDtoValidator : BaseDtoValidator<EntityMaximumAgeDto>
    {
        public EntityMaximumAgeDtoValidator()
        {
            RuleFor(x => x.MaximumAge)
                .GreaterThanOrEqualTo(1).WithMessage(ValidationMessages.ValidAge(1, ValidationMessages.MaximumAge))
                .When(x => x.HasMaximumAge)
                .WithMessage(ValidationMessages.Required(ValidationMessages.MaximumAge));

            RuleFor(x => x.HasMaximumAge)
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.MaximumAge));
        }
    }
}