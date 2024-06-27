namespace MedExchange.BAL.Domains.Location.Validators
{
    public class LocationForCreateDtoValidator : AbstractValidator<LocationForCreateDto>
    {
        public LocationForCreateDtoValidator()
        {
            RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name))
           .MinimumLength(3).WithMessage(ValidationMessages.MinimumLength(3));

            RuleFor(dto => dto.Address).SetValidator(new AddressesForCreateDtoValidator());
        }
    }
}