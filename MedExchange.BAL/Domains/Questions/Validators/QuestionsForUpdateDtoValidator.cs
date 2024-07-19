namespace MedExchange.BAL.Domains.Question.Validators
{
    public class QuestionsForUpdateDtoValidator : BaseDtoValidator<QuestionsForUpdateDto>
    {
        public QuestionsForUpdateDtoValidator()
        {
            RuleFor(c => c.Question).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Question))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Question));
        }
    }
}