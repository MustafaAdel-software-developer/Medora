public record EntitiesToBeJoinedReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the Id of the entity.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets the name of the entity.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the detailed address of the entity.
    /// </summary>
    public AddressesForReadDto Address { get; set; }

    /// <summary>
    /// Gets or sets the URL of the entity's image.
    /// </summary>
    public string? EntityImageURL { get; set; }

    /// <summary>
    /// Gets or sets the description of the entity.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the joining date of the entity.
    /// </summary>
    public DateTime? JoiningDate { get; set; }
    public bool IsMember { get; set; } = false;
}