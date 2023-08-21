namespace MedExchange.Common.Dtos.TwilioService
{
    /// <summary>
    /// Data transfer object for SMS information.
    /// </summary>
    public record SmsData : BaseDto
    {
        /// <summary>
        /// Gets or sets the phone number to which the SMS is sent.
        /// </summary>
        public string ToPhoneNumber { get; set; }
    }

}