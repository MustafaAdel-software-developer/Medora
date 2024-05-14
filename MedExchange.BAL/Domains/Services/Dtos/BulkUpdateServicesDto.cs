namespace MedExchange.BAL.Domains.Service.Dtos;
/// <summary>
/// Represents a data transfer object (DTO) for bulk updating services.
/// </summary>
public record BulkUpdateServicesDto
{
    /// <summary>
    /// Gets or sets the list of service IDs to be updated.
    /// </summary>
    public List<Guid> ServicesIds { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the services should be published.
    /// </summary>
    public bool IsPublished { get; set; }
}

