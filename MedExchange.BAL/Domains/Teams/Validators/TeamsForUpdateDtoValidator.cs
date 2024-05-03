namespace MedExchange.BAL.Domains.Team.Validators
{
    public class TeamsForUpdateDtoValidator : BaseDtoValidator<TeamsForUpdateDto>
    {
        public TeamsForUpdateDtoValidator()
        {
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name));

        }
    }
}
