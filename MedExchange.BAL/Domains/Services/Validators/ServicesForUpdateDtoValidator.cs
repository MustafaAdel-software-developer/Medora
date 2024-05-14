public class ServicesForUpdateDtoValidator : BaseDtoValidator<ServicesForUpdateDto>
{
    public ServicesForUpdateDtoValidator()
    {
        //RuleFor(c => c.Name).Cascade(CascadeMode.Stop).NotEmpty()
        //    .WithMessage(ValidationMessages.NotNull(ValidationMessages.Name))
        //    .NotNull().MinimumLength(8);
        //RuleFor(c => c.Description).Cascade(CascadeMode.Stop).NotEmpty().NotNull().MinimumLength(20);
        //RuleFor(c => c.Name).Cascade(CascadeMode.Stop).NotEmpty().NotNull().MinimumLength(8);
    }
}