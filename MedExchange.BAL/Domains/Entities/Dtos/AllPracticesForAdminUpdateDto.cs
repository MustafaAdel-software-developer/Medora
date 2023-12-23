namespace MedExchange.BAL.Domains.Entities.Dtos
{
    /// <summary>
    /// Data transfer object for updating all practices for admin.
    /// </summary>
    public record AllPracticesForAdminUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the ID of the practice.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the practice is enabled.
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the note for disabling the practice.
        /// </summary>
        public string DisableNote { get; set; }
    }

}
