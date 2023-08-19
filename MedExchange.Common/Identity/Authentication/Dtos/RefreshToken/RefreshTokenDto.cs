namespace MedExchange.Common.Identity.Authentication.Dtos.RefreshToken
{
    /// <summary>
    /// Data transfer object (DTO) for requesting a token refresh.
    /// </summary>
    public record RefreshTokenDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the JWT token for authentication.
        /// </summary>
        //public string JwtToken { get; set; }

        /// <summary>
        /// Gets or sets the refresh token used for obtaining a new authentication token.
        /// </summary>
        public string RefreshToken { get; set; }
        public string? ImpersonatedBy { get; set; }
    }
}