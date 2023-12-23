public record EntityWithAssignTaxonomiesForCreateDto : BaseDto
{
    public EntityForCreateDto Entity { get; set; }
    public AssignTaxonomiesForCreateDto AssignTaxonomies { get; set; }
}