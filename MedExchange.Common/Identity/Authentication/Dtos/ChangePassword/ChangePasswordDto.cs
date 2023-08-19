namespace MedExchange.Common.Identity.Authentication.Dtos.ChangePassword
{
    /// <summary>
    /// Data transfer object for changing a user's password.
    /// </summary>
    public record ChangePasswordDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the current password of the user.
        /// </summary>
        public string CurrentPassword { get; set; }

        /// <summary>
        /// Gets or sets the new password for the user.
        /// </summary>
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the confirmation of the new password.
        /// </summary>
        public string ConfirmPassword { get; set; }
    }
}
