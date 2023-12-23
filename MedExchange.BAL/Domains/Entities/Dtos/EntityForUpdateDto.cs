public record EntityForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the entity.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the principal address of the entity.
    /// </summary>
    public string EntityPrincipalAddress { get; set; }

    /// <summary>
    /// Gets or sets the "Doing Business As" name of the entity.
    /// </summary>
    public string? DoingBusinessAsName { get; set; }

    /// <summary>
    /// Gets or sets the registered agent address of the entity.
    /// </summary>
    public string? RegisteredAgentAddress { get; set; }

    /// <summary>
    /// Gets or sets the type of the entity.
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the ID of the entity image.
    /// </summary>
    public Guid? EntityImage { get; set; }

    /// <summary>
    /// Gets or sets the description of the entity.
    /// </summary>
    public string? Description { get; set; }
}