namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    /// <summary>
    /// Data transfer object for sending a payment link via email or SMS.
    /// </summary>
    public class SendPaymentLinkDto
    {
        /// <summary>
        /// Gets or sets the email data for sending the payment link.
        /// </summary>
        public SendPaymentLinkByEmailDto EmailData { get; set; }

        /// <summary>
        /// Gets or sets the SMS data for sending the payment link.
        /// </summary>
        public SmsData SMSData { get; set; }

        /// <summary>
        /// Gets or sets the message options for sending the payment link.
        /// </summary>
        public MessageOptions MessageOptions { get; set; }
    }

}
