public class EntityForUpdateDtoValidator : BaseDtoValidator<EntityForUpdateDto>
{
    public EntityForUpdateDtoValidator()
    {
        RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name))
            .MinimumLength(8).WithMessage(ValidationMessages.MinimumLength(8));

        RuleFor(c => c.EntityType).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityType))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityType));
    }
}