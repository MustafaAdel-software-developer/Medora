public class EntityWithAssignTaxonomiesForCreateDtoValidator : BaseDtoValidator<EntityWithAssignTaxonomiesForCreateDto>
{
    public EntityWithAssignTaxonomiesForCreateDtoValidator()
    {
        RuleFor(dto => dto.Entity).SetValidator(new EntityForCreateDtoValidator());
        RuleFor(dto => dto.AssignTaxonomies).SetValidator(new AssignTaxonomiesForCreateDtoValidator());
    }
}