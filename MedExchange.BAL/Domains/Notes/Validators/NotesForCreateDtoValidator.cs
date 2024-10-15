namespace MedExchange.BAL.Domains.Notes.Validators
{
    public class NotesForCreateDtoValidator : BaseDtoValidator<NotesForCreateDto>
    {
        public NotesForCreateDtoValidator()
        {
            RuleFor(c => c.NoteBody).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.NoteBody))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.NoteBody))
            .MinimumLength(8).WithMessage(ValidationMessages.MinimumLength(8));
        }
    }
}