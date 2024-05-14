namespace MedExchange.BAL.Domains.Service.Dtos;

/// <summary>
/// Represents a billable item with detailed information.
/// </summary>
public class BillableItem
{
    /// <summary>
    /// Gets or sets the unique identifier of the billable item.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the short description of the billable item.
    /// </summary>
    public string ShortDescription { get; set; }

    /// <summary>
    /// Gets or sets the long description of the billable item.
    /// </summary>
    public string LongDescription { get; set; }

    /// <summary>
    /// Gets or sets the description of the billable item.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the HCPCS (Healthcare Common Procedure Coding System) code of the billable item.
    /// </summary>
    public string Hcpcs { get; set; }

    /// <summary>
    /// Gets or sets the first modifier code of the billable item.
    /// </summary>
    public string? Mod1 { get; set; }

    /// <summary>
    /// Gets or sets the second modifier code of the billable item.
    /// </summary>
    public string? Mod2 { get; set; }

    /// <summary>
    /// Gets or sets the third modifier code of the billable item.
    /// </summary>
    public string? Mod3 { get; set; }

    /// <summary>
    /// Gets or sets the fourth modifier code of the billable item.
    /// </summary>
    public string? Mod4 { get; set; }

    /// <summary>
    /// Gets or sets the charge amount of the billable item.
    /// </summary>
    public decimal ChargeAmount { get; set; }

    /// <summary>
    /// Gets or sets the attribute type of the billable item.
    /// </summary>
    public AttributeType AttributeType { get; set; }

    /// <summary>
    /// Gets or sets the classification of the billable item.
    /// </summary>
    public Classification Classification { get; set; }

    /// <summary>
    /// Gets or sets the value of the attribute type of the billable item.
    /// </summary>
    public string? AttributeTypeValue { get; set; }

    /// <summary>
    /// Gets or sets the default units of the billable item.
    /// </summary>
    public int DefaultUnits { get; set; }

    /// <summary>
    /// Gets or sets the CPT (Current Procedural Terminology) code of the billable item.
    /// </summary>
    public CptCodesForReadDto CptCode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the billable item is enabled.
    /// </summary>
    public bool IsEnabled { get; set; }

    /// <summary>
    /// Gets or sets the index of the billable item.
    /// </summary>
    [JsonIgnore]
    public int Index { get; set; }

    /// <summary>
    /// Gets or sets the units of the billable item.
    /// </summary>
    public int Units { get; set; }
}