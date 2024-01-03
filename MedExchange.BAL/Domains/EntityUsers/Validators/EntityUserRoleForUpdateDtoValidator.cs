public class EntityUserRoleForUpdateDtoValidator : AbstractValidator<EntityUserRoleForUpdateDto>
{
    public EntityUserRoleForUpdateDtoValidator()
    {
        RuleFor(dto => dto.ApplicationUserId)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ApplicationUserId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ApplicationUserId));
        RuleFor(dto => dto.EntityId)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
        RuleFor(dto => dto.Role)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Role))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Role));
    }
}
