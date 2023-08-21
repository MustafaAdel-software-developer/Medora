namespace MedExchange.Common.Dtos.UsersDtos
{
    /// <summary>
    /// Data transfer object representing admin users for reading purposes.
    /// </summary>
    public record AdminsUsersForReadDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the admin user.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the email address of the admin user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the username of the admin user.
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// Gets or sets the isEnabled of the admin user.
        /// </summary>
        public bool IsEnabled { get; set; }
    }

}
