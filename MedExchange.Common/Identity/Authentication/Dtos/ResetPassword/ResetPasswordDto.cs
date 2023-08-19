namespace MedExchange.Common.Identity.Authentication.Dtos.ResetPasswordDto
{
    /// <summary>
    /// Data transfer object (DTO) for resetting a user's password.
    /// </summary>
    public record ResetPasswordDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the new password for the user (required).
        /// </summary>
        public string Password { get; set; } = null!;

        /// <summary>
        /// Gets or sets the confirmation of the new password (required).
        /// </summary>
        public string ConfirmPassword { get; set; } = null!;

        /// <summary>
        /// Gets or sets the email address associated with the user (required).
        /// </summary>
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the token for password reset (required).
        /// </summary>
        public string Token { get; set; } = null!;
    }
}