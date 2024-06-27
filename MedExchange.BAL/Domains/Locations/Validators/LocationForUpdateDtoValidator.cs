namespace MedExchange.BAL.Domains.Location.Validators
{
    public class LocationForUpdateDtoValidator : BaseDtoValidator<LocationForUpdateDto>
    {
        public LocationForUpdateDtoValidator()
        {
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name))
           .MinimumLength(3).WithMessage(ValidationMessages.MinimumLength(3));

            RuleFor(dto => dto.Address).SetValidator(new AddressesForUpdateDtoValidator());
        }
    }
}