namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class ExistImpersonateUserInPracticeDtoValidator : BaseDtoValidator<ExistImpersonateUserInPracticeDto>
    {
        public ExistImpersonateUserInPracticeDtoValidator()
        {
            RuleFor(dto => dto.CurrentRefreshToken)
              .NotEmpty()
              .NotEmpty();
        }
    }
}
