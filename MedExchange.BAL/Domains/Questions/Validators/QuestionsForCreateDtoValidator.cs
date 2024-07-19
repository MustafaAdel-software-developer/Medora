namespace MedExchange.BAL.Domains.Question.Validators
{
    public class QuestionsForCreateDtoValidator : BaseDtoValidator<QuestionsForCreateDto>
    {
        public QuestionsForCreateDtoValidator()
        {
            RuleFor(c => c.Question).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Question))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Question));

        }
    }
}