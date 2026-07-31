public class NPIsForCreateDtoValidator : BaseDtoValidator<NPIsForCreateDto>
{
    public NPIsForCreateDtoValidator()
    {
        RuleFor(c => c.NpiNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.NPINumber))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.NPINumber))
            .Matches(@"^\d{10}$").WithMessage(ValidationMessages.PleaseEnterAValidNPI);
    }
}