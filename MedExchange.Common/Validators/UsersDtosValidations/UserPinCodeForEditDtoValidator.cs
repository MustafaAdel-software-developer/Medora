namespace MedExchange.Common.Validators.UsersDtosValidations
{
    public class UserPinCodeForEditDtoValidator : BaseDtoValidator<UserPinCodeForEditDto>
    {
        public UserPinCodeForEditDtoValidator()
        {
            // validate user id
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User id is required");
            // check if new pin code is not equal to old pin code
            RuleFor(x => x.NewPinCode)
                .NotEqual(x => x.OldPinCode)
                .WithMessage("please enter a pin code that you didn't use before!");
            //new pin code rules
            RuleFor(x => x.NewPinCode)
                .NotEmpty()
                .WithMessage("Pin code is required")
                .MinimumLength(4)
                .WithMessage("Pin code must be at least 4 digits")
                .MaximumLength(12)
                .WithMessage("Pin code must be at most 12 digits")
                .Matches(@"^\d+$")
                .WithMessage("Pin code must be numeric");
        }
    }
}