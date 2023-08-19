namespace MedExchange.Common.Identity.Authentication.Dtos.Register
{
    /// <summary>
    /// Data transfer object for sending a phone number confirmation code.
    /// </summary>
    public record PhoneNumbersConfirmationDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the phone number to which the confirmation code will be sent.
        /// </summary>
        public string PhoneNumber { get; set; }
    }
}
