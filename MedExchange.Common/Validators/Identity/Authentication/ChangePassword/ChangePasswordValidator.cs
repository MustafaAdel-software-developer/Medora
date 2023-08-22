namespace MedExchange.Common.Validators.Identity.Authentication.ChangePassword
{
    public class ChangePasswordDtoValidator : BaseDtoValidator<ChangePasswordDto> 
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(dto => dto.CurrentPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required(ValidationMessages.Password));

            RuleFor(dto => dto.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Password))
            .MinimumLength(8).WithMessage(ValidationMessages.PasswordMustBeAtLeast8CharactersLong)
            .Must(ContainCharactersAndNumbers).WithMessage(ValidationMessages.ContainCharactersAndNumbers)
            .Must(ContainUpperCaseLetter).WithMessage(ValidationMessages.PasswordMustContainUpperCaseLetter)
            .Must(ContainLowerCaseLetter).WithMessage(ValidationMessages.PasswordMustContainLowerCaseLetter);

            RuleFor(dto => dto.ConfirmPassword)
            .Cascade(CascadeMode.Stop)
            .Equal(dto => dto.NewPassword).WithMessage(ValidationMessages.PasswordsDoNotMatch);
        }

        private bool ContainCharactersAndNumbers(string password)
        {
            return password.Any(char.IsLetter) && password.Any(char.IsDigit);
        }

        private bool ContainUpperCaseLetter(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Any(char.IsUpper);
        }

        private bool ContainLowerCaseLetter(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Any(char.IsLower);
        }
    }
}
