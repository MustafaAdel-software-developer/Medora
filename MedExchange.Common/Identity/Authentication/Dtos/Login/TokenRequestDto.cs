namespace MedExchange.Common.Identity.Authentication.Dtos.Login
{
    /// <summary>
    /// Data transfer object (DTO) for requesting an authentication token.
    /// </summary>
    public record TokenRequestDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the email address associated with the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the user's password for authentication.
        /// </summary>
        public string Password { get; set; }
    }
}