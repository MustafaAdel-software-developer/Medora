namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    /// <summary>
    /// Data transfer object for sending a payment link by email.
    /// </summary>
    public class SendPaymentLinkByEmailDto
    {
        /// <summary>
        /// Gets or sets the email address to which the payment link should be sent.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the username associated with the payment link.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the patient flag associated with the payment link.
        /// </summary>
        public bool IsPatient { get; set; }
    }
}