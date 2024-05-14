namespace MedExchange.BAL.Domains.Service.Validators;
public class ServicesForCreateDtoValidator : BaseDtoValidator<ServicesForCreateDto>
{
    public ServicesForCreateDtoValidator()
    {
        RuleFor(s => s.Name)
         .Cascade(CascadeMode.Stop)
         .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
         .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name));

        RuleFor(s => s.Description)
         .Cascade(CascadeMode.Stop)
         .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Description))
         .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Description));

        RuleForEach(s => s.Locations)
         .Cascade(CascadeMode.Stop)
         .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LocationId))
         .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.LocationId));

        RuleForEach(s => s.Billables)
         .Cascade(CascadeMode.Stop)
         .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Billables))
         .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Billables));
    }
   
}
