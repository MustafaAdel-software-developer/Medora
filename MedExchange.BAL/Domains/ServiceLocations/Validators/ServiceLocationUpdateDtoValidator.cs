namespace MedExchange.BAL.Domain.ServiceLocations.Validators
{
    public class ServiceLocationUpdateDtoValidator : BaseDtoValidator<ServiceLocationUpdateDto>
    {
        public ServiceLocationUpdateDtoValidator()
        {
            RuleFor(sl => sl.ServiceId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ServiceId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ServiceId));
            
            RuleFor(sl => sl.LocationId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LocationId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.LocationId));
        }
    }
}
