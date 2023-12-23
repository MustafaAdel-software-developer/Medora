public record EntityWithAssignTaxonomiesForReadDto : BaseDto
{
    public EntityForReadDto Entity { get; set; }
    public AssignTaxonomiesForReadDto AssignTaxonomies { get; set; }
}