namespace MedExchange.Common.Validators.UsersDtosValidations
{
    public class UserSettingsForUpdateDtoValidations : BaseDtoValidator<UserSettingsForUpdateDto>
    {
        public UserSettingsForUpdateDtoValidations()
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

            RuleFor(dto => dto.PhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PhoneNumber))
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);

            RuleFor(dto => dto.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.DateOfBirth))
                .Must(BeAValidDateOfBirth).WithMessage(ValidationMessages.InvalidDateOfBirth);

            RuleFor(dto => dto.Gender)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Gender))
                .IsInEnum().WithMessage(ValidationMessages.InvalidGender);
        }

        private bool BeAValidDateOfBirth(DateTime dateOfBirth)
        {
            if (dateOfBirth > DateTime.Today)
                return false;

            var minimumAge = 18;
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age))
                age--;
            return age >= minimumAge;
        }
    }
}