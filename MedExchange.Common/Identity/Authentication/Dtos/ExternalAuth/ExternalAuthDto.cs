namespace MedExchange.Common.Identity.Authentication.Dtos
{
    /// <summary>
    /// Data transfer object for external authentication information.
    /// </summary>
    public record ExternalAuthDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the authentication provider name.
        /// </summary>
        public string Provider { get; set; }

        /// <summary>
        /// Gets or sets the ID token associated with the external authentication.
        /// </summary>
        public string IdToken { get; set; }
        /// <summary>
        /// Gets or sets the ID token associated with the external authentication.
        /// </summary>
        public string? AccessToken { get; set; }
    }
}