public record MedicalLicenseForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the license number of the medical license.
    /// </summary>
    public string LicenseNumber { get; set; }
    /// <summary>
    /// Gets or sets the unique identifier of the state associated with the medical license.
    /// </summary>
    public Guid StateId { get; set; }
}