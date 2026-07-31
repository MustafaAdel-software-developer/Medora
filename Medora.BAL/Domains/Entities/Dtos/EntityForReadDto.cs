public record EntityForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the ID of the entity.
    /// </summary>
    public Guid? Id { get; set; }
    /// <summary>
    /// Gets or sets the Name of the entity.
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Gets or sets the Owner Email of the entity.
    /// </summary>
    public string OwnerEmail { get; set; }
    /// <summary>
    /// Gets or sets the IsApproved of the entity.
    /// </summary>
    public bool IsApproved { get; set; }
    public Guid EntityPrincipalAddressId { get; set; }
    /// <summary>
    /// Gets or sets the EntityPrincipalAddress of the entity.
    /// </summary>
    public AddressesForReadDto EntityPrincipalAddress { get; set; }
    /// <summary>
    /// Gets or sets the Type of the entity.
    /// </summary>
    public EntityType EntityType { get; set; }
    /// <summary>
    /// Gets or sets the URL image of the entity.
    /// </summary>

    public Guid? EntityImage { get; set; }

    public string? ImageUrl { get; set; }
    /// <summary>
    /// Gets or sets the Description of the entity.
    /// </summary>
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal Fees { get; set; }
    public bool SupplyFees { get; set; } = false;
}