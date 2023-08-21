namespace MedExchange.Common.Dtos.EmailService
{
    /// <summary>
    /// Data transfer object for resending a confirmation email.
    /// </summary>
    public record ReSendConfirmationEmailDto :BaseDto
    {
        /// <summary>
        /// Gets or sets the email address to which the confirmation email should be sent.
        /// </summary>
        public string Email { get; set; }
    }

}