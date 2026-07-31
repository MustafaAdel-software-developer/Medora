/// <summary>
/// Represents a Data Transfer Object (DTO) for creating an entity.
/// </summary>
public record EntityForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the entity.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the optional "Doing Business As" (DBA) name of the entity.
    /// </summary>
    public string? DoingBusinessAsName { get; set; }

    /// <summary>
    /// Gets or sets the type of the entity (e.g., Corporation, LLC, etc.).
    /// </summary>
    public EntityType EntityType { get; set; }

    /// <summary>
    /// Gets or sets the optional name of the technical support contact for the entity.
    /// </summary>
    public string? TechnicalSupportName { get; set; }

    /// <summary>
    /// Gets or sets the phone number for technical support.
    /// </summary>
    public string TechnicalSupportPhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the email address for technical support.
    /// </summary>
    public string TechnicalSupportEmail { get; set; }
    /// <summary>
    /// Gets or sets the file upload information for the entity image associated with the identification.
    /// </summary>
    public FileUploadDto EntityImageFile { get; set; }
    /// <summary>
    /// Gets The Time Zone from the browser when the account is setup.
    /// </summary>
    public string DefaultTimeZone { get; set; }
}