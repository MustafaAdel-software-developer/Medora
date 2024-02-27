public class JoiningRequestsForCreateDtoValidator : BaseDtoValidator<JoiningRequestsForCreateDto>
{
    public JoiningRequestsForCreateDtoValidator()
    {
        RuleFor(c => c.ApplicationUserId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ApplicationUserId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ApplicationUserId));

        RuleFor(c => c.EntityId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
    }
}