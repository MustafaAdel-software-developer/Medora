public class EntityForCreateDtoValidator : BaseDtoValidator<EntityForCreateDto>
{
    public EntityForCreateDtoValidator()
    {
        RuleFor(c => c.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Name))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Name))
            .MinimumLength(3).WithMessage(ValidationMessages.MinimumLength(3));

        RuleFor(c => c.EntityType).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityType))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityType));

       
        RuleFor(c => c.TechnicalSupportPhoneNumber).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TechnicalSupportPhoneNumber))
        .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TechnicalSupportPhoneNumber));

        RuleFor(c => c.TechnicalSupportEmail).Cascade(CascadeMode.Stop)
           .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress)
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TechnicalSupportEmail))
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TechnicalSupportEmail));
       
        RuleFor(c => c.TechnicalSupportPhoneNumber).Cascade(CascadeMode.Stop)
                .Matches(@"^(?:\+?1[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
    }
}