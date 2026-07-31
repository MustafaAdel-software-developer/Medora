public class AssignTaxonomiesForCreateDtoValidator : BaseDtoValidator<AssignTaxonomiesForCreateDto>
{
    public AssignTaxonomiesForCreateDtoValidator()
    {
        RuleFor(c => c.TaxonomyId).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxonomyId));

        RuleFor(c => c.IsPrimary).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.IsPrimary));
    }
}