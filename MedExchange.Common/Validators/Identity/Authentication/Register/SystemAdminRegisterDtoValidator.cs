namespace MedExchange.Common.Validators.Identity.Authentication.Register
{
    public class SystemAdminRegisterDtoValidator : BaseDtoValidator<SystemAdminRegisterDto>
    {
        public SystemAdminRegisterDtoValidator()
        {
            RuleFor(dto => dto.FirstName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FirstName));

            RuleFor(dto => dto.LastName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LastName));

            RuleFor(dto => dto.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EmailAddress))
                .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

            RuleFor(dto => dto.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Password))
                .MinimumLength(8).WithMessage(ValidationMessages.PasswordMustBeAtLeast8CharactersLong)
                .Must(ContainCharactersAndNumbers).WithMessage(ValidationMessages.ContainCharactersAndNumbers)
                .Must(ContainUpperCaseLetter).WithMessage(ValidationMessages.PasswordMustContainUpperCaseLetter)
                .Must(ContainLowerCaseLetter).WithMessage(ValidationMessages.PasswordMustContainLowerCaseLetter);

            RuleFor(dto => dto.ConfirmPassword)
                .Cascade(CascadeMode.Stop)
                .Equal(dto => dto.Password).WithMessage(ValidationMessages.PasswordsDoNotMatch);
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
