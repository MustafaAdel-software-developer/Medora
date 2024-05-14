namespace MedExchange.BAL.Domains.Service.Validators;
public class ServiceLocationsForCreateDtoValidator : BaseDtoValidator<ServiceLocationsForCreateDto>
{
    public ServiceLocationsForCreateDtoValidator()
    {
        RuleFor(s => s.LocationId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LocationId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.LocationId));

        RuleFor(s => s.ServiceId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ServiceId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ServiceId));
    }
}
