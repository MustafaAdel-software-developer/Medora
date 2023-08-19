namespace MedExchange.Common.Identity.Authentication.Dtos.Register
{
    /// <summary>
    /// Data transfer object for verifying a phone number using a confirmation code.
    /// </summary>
    public record VerifyPhoneNumbersDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the phone number to be verified.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the confirmation code used for verification.
        /// </summary>
        public string ConfirmationCode { get; set; }
    }
}
