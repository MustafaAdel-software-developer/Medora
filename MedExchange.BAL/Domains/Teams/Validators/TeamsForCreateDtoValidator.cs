namespace MedExchange.BAL.Domains.Team.Validators
{
    public class TeamsForCreateDtoValidator : BaseDtoValidator<TeamsForCreateDto>
    {
        public TeamsForCreateDtoValidator()
        {
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name));

        }
    }
}
