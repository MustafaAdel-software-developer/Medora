public record EntityUserWithAssignTaxonomiesForReadDto : BaseDto
{
    public EntityUserForReadDto EntityUsers { get; set; }
    public AssignTaxonomiesForReadDto AssignTaxonomies { get; set; }
}