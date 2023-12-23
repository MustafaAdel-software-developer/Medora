public record EntityForDetailedReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the ID of the entity.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets the Name of the entity.
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Gets or sets the IsApproved of the entity.
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Gets or sets the EntityPrincipalAddress of the entity.
    /// </summary>
    public Guid EntityPrincipalAddressId { get; set; }
    public AddressesForReadDto EntityPrincipalAddress { get; set; }
    /// <summary>
    /// Gets or sets the DoingBusinessAsName of the entity.
    /// </summary>
    public string? DoingBusinessAsName { get; set; }
    /// <summary>
    /// Gets or sets the RegisteredAgentAddress of the entity.
    /// </summary>
    public AddressesForReadDto? RegisteredAgentAddress { get; set; }
    /// <summary>
    /// Gets or sets the TechnicalSupportName of the entity.
    /// </summary>
    public string? TechnicalSupportName { get; set; }
    /// <summary>
    /// Gets or sets the TechnicalSupportPhoneNumber of the entity.
    /// </summary>
    public string? TechnicalSupportPhoneNumber { get; set; }
    /// <summary>
    /// Gets or sets the TechnicalSupportEmail of the entity.
    /// </summary>
    public string? TechnicalSupportEmail { get; set; }
    /// <summary>
    /// Gets or sets the EntityType of the entity.
    /// </summary>
    public EntityType EntityType { get; set; }
    /// <summary>
    /// Gets or sets the Image of the entity.
    /// </summary>
    public Guid? EntityImage { get; set; }
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets the Description of the entity .
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Gets or sets the CreatedAt time of the entity.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// check if the entity has at least one provider
    /// </summary>
    public bool ProviderExist { get; set; }
    public int MaxOrdersQuantity { get; set; }
    public decimal Fees { get; set; }
    public decimal SupplyFees { get; set; }
    public decimal ServiceChargeCapacity { get; set; }
    public bool IsBannerRead { get; set; }
    public bool IsCheckListClosed { get; set; }
}