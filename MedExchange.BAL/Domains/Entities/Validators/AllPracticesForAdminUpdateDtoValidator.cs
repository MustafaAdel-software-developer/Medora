namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class AllPracticesForAdminUpdateDtoValidator : BaseDtoValidator<AllPracticesForAdminUpdateDto>
    {
        public AllPracticesForAdminUpdateDtoValidator()
        {
            RuleFor(c => c.Id).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId))
            .NotEqual(Guid.Empty).WithMessage(ValidationMessages.Required(ValidationMessages.EntityId));

          

            RuleFor(c => c.DisableNote).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.NoteBody)).When(c => !c.IsEnabled)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.NoteBody)).When(c => !c.IsEnabled)
            .WithMessage(ValidationMessages.Required(ValidationMessages.NoteBody));
        }
    }
}