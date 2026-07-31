/// <summary>
/// Represents a Data Transfer Object (DTO) for creating addresses.
/// </summary>
public record AddressesForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the first line of the address.
    /// </summary>
    public string LineOne { get; set; }

    /// <summary>
    /// Gets or sets the optional second line of the address (if applicable).
    /// </summary>
    public string? LineTwo { get; set; }

    /// <summary>
    /// Gets or sets the state of the address.
    /// </summary>
    public string State { get; set; }

    /// <summary>
    /// Gets or sets the optional city of the address (if applicable).
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Gets or sets the ZIP code of the address.
    /// </summary>
    public string ZipCode { get; set; }
}