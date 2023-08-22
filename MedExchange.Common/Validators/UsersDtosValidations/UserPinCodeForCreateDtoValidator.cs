namespace MedExchange.Common.Validators.UsersDtosValidations
{
    public class UserPinCodeForCreateDtoValidator : BaseDtoValidator<UserPinCodeForCreateDto>
    {
        public UserPinCodeForCreateDtoValidator()
        {
            // validate pin code
            RuleFor(x => x.PinCode)
                .NotEmpty()
                .WithMessage("Pin code is required")
                .MinimumLength(4)
                .WithMessage("Pin code must be at least 4 digits")
                .MaximumLength(12)
                .WithMessage("Pin code must be at most 12 digits")
                .Matches(@"^\d+$")
                .WithMessage("Pin code must be numeric");

            RuleFor(dto => dto.ConfirmPinCode)
                .Cascade(CascadeMode.Stop)
                .Equal(dto => dto.PinCode).WithMessage(ValidationMessages.PinCodesDoNotMatch);
        }
    }
}