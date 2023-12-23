namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class EntityMinimumAgeDtoValidator : BaseDtoValidator<EntityMinimumAgeDto>
    {
        public EntityMinimumAgeDtoValidator()
        {
            RuleFor(x => x.MinimumAge)
                .GreaterThanOrEqualTo(1).WithMessage(ValidationMessages.ValidAge(1, ValidationMessages.MinimumAge))
                .When(x => x.HasMinimumAge)
                .WithMessage(ValidationMessages.Required(ValidationMessages.MinimumAge));

            RuleFor(x => x.HasMinimumAge)
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.MinimumAge));
        }
    }
}