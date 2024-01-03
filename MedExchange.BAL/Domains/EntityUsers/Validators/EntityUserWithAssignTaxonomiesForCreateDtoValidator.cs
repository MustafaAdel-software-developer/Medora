public class EntityUserWithAssignTaxonomiesForCreateDtoValidator : BaseDtoValidator<EntityUserWithAssignTaxonomiesForCreateDto>
{
    public EntityUserWithAssignTaxonomiesForCreateDtoValidator()
    {
        RuleFor(dto => dto.EntityUsers).SetValidator(new EntityUserForCreateDtoValidator());
        RuleFor(dto => dto.AssignTaxonomies).SetValidator(new AssignTaxonomiesForCreateDtoValidator());
    }
}