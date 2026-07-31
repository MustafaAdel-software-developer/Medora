/// <summary>
/// Data transfer object (DTO) for Reading an identification record.
/// </summary>
public record IdentificationForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the unique identifier of the identification.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the model type of the EntityType.
    /// </summary>
    public string ModelId { get; set; }

    public EntityType ModelType { get; set; }

    /// <summary>
    /// Gets or sets the Tax ID associated with the identification.
    /// </summary>
    public string TaxID { get; set; }
    /// <summary>
    /// Gets or sets the unique identifier of the identity image associated with the identification.
    /// </summary>
    public string? IdentityImageId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the selfie image associated with the identification.
    /// </summary>
    public string? SelfieImageId { get; set; }

    /// <summary>
    /// Gets or sets the  identity image path  for the identification.
    /// </summary>
    public FileBase64ReadDto? IdentityImage { get; set; }
    /// <summary>
    /// Gets or sets the IdentityImageType.
    /// </summary>
    public string? IdentityImageType { get; set; }
    /// <summary>
    /// Gets or sets the  selfie image path for the identification.
    /// </summary>
    public FileBase64ReadDto? SelfieImage { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the application user associated with the identification.
    /// </summary>
    public string ApplicationUserId { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the entity associated with the identification.
    /// </summary>
    public Guid EntityId { get; set; }
}