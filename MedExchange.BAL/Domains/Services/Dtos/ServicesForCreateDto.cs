/// <summary>
/// Data transfer object for creating a service.
/// </summary>
public record ServicesForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the name of the service.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the description of the service.
    /// </summary>
    public string Description { get; set; }
    /// <summary>
    /// Gets or sets the type of the service.
    /// </summary>
    public ServiceType ServiceType { get; set; }
    /// <summary>
    /// Gets or sets the list of locations associated with the service.
    /// </summary>
    public List<Guid> Locations { get; set; }
    /// <summary>
    /// Gets or sets the list of locations associated with the service rules.
    /// </summary>
    public List<Guid>? RulesLocations { get; set; }

    /// <summary>
    /// Gets or sets the list of billable items ids associated with the service.
    /// </summary>
    public List<Guid> Billables { get; set; }
    /// <summary>
    /// Gets or sets the list of billable items ids associated with the service rules.
    /// </summary>
    public List<Guid>? RulesBillables { get; set; }

    /// <summary>
    /// Gets or sets the list of Categories ids associated with the service rules.
    /// </summary>
    public List<string>? Categories { get; set; }

    /// <summary>
    /// Gets or sets the JSON representation of the service.
    /// </summary>
    public string ServiceJson { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the service is a template.
    /// </summary>
    public bool IsTemplate { get; set; } = false;
    /// <summary>
    /// Gets or sets a value indicating whether the service is internal or not.
    /// </summary>
    public bool InternalOnly { get; set; } = false;
    /// <summary>
    /// Gets or sets a value indicating whether send a check-in pass to the patient or not.
    /// </summary>
    public bool SendCheckInPass { get; set; }
}