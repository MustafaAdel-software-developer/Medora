public record EntitiesToBeJoinedCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the entity.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the ID of the principal address for the entity.
    /// </summary>
    public Guid EntityPrincipalAddressId { get; set; }

    /// <summary>
    /// Gets or sets the ID of the entity image.
    /// </summary>
    public Guid? EntityImage { get; set; }

    /// <summary>
    /// Gets or sets the description of the entity.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the ID of the identification for the entity.
    /// </summary>
    public Guid? IdentificationId { get; set; }
}