public class AddressesForUpdateDtoValidator : BaseDtoValidator<AddressesForUpdateDto>
{
    public AddressesForUpdateDtoValidator()
    {
        RuleFor(c => c.LineOne).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.LineOne))
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LineOne));

        RuleFor(c => c.City).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.City))
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.City));

        RuleFor(c => c.State).Cascade(CascadeMode.Stop)
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.State))
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.State));

        RuleFor(c => c.ZipCode).Cascade(CascadeMode.Stop)
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ZipCode))
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ZipCode))
            .Matches("^[0-9]{5}$").WithMessage(ValidationMessages.MatchesPattern(ValidationMessages.ZipCode));
    }
}