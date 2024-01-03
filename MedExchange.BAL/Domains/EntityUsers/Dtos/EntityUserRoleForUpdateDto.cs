/// <summary>
/// Data transfer object for updating the role of a user within an entity.
/// </summary>
public class EntityUserRoleForUpdateDto
{
    /// <summary>
    /// Gets or sets the application user's ID.
    /// </summary>
    public string ApplicationUserId { get; set; }

    /// <summary>
    /// Gets or sets the entity's ID.
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// Gets or sets the role of the user within the entity.
    /// </summary>
    public Roles Role { get; set; }
}

