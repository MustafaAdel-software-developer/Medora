public class AssignTaxonomiesForUpdateDtoValidator : BaseDtoValidator<AssignTaxonomiesForUpdateDto>
{
    public AssignTaxonomiesForUpdateDtoValidator()
    {
        RuleFor(c => c.TaxonomyId).Cascade(CascadeMode.Stop)
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxonomyId));

        RuleFor(c => c.IsPrimary).Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.IsPrimary));
    }
}