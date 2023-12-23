namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class EditFessAndMaxChargeForAllPracticesDtoValidator : BaseDtoValidator<EditFessAndMaxChargeForAllPracticesDto>
    {
        public EditFessAndMaxChargeForAllPracticesDtoValidator()
        {
            RuleFor(c => c.Id)
             .Cascade(CascadeMode.Stop)
             .NotEmpty()
             .NotNull();

            RuleFor(c => c.Fees).Cascade(CascadeMode.Stop)
             .LessThanOrEqualTo(50)
             .GreaterThan(-1);

            RuleFor(c => c.InternalPracticeFees).Cascade(CascadeMode.Stop)
            .LessThanOrEqualTo(50)
            .GreaterThan(-1);

            RuleFor(c => c.ServiceChargeCapacity).Cascade(CascadeMode.Stop)
            .GreaterThan(0);
        }
    }
}
