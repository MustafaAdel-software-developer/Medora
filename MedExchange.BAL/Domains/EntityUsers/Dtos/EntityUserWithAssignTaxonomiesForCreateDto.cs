public record EntityUserWithAssignTaxonomiesForCreateDto : BaseDto
{
    public EntityUserForCreateDto EntityUsers { get; set; }
    public AssignTaxonomiesForCreateDto AssignTaxonomies { get; set; }
}