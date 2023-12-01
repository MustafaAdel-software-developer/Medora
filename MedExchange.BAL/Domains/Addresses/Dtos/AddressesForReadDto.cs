public record AddressesForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the LineOne of the Address.
    /// </summary>
    public string LineOne { get; set; }
    /// <summary>
    /// Gets or sets the LineTwo of the Address.
    /// </summary>
    public string? LineTwo { get; set; }
    /// <summary>
    /// Gets or sets the State of the Address.
    /// </summary>
    public string State { get; set; }
    /// <summary>
    /// Gets or sets the City of the Address.
    /// </summary>
    public string City { get; set; }
    /// <summary>
    /// Gets or sets the ZipCode of the Address.
    /// </summary>
    public string ZipCode { get; set; }
}