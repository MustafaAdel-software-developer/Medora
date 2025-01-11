namespace MedExchange.BAL.Domains.PaymentMethods.Dtos
{
    /// <summary>
    /// Data transfer object for creating internal payments.
    /// </summary>
    public record InternalPaymentForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the email associated with the payment.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the name associated with the payment.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the credit card number for the payment.
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// Gets or sets the expiry month of the credit card.
        /// </summary>
        public long ExpiryMonth { get; set; }

        /// <summary>
        /// Gets or sets the expiry year of the credit card.
        /// </summary>
        public long ExpiryYear { get; set; }

        /// <summary>
        /// Gets or sets the CVC of the credit card.
        /// </summary>
        public string Cvc { get; set; }

        /// <summary>
        /// Gets or sets the amount of the payment.
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL after payment completion.
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// Gets or sets the order ID associated with the payment.
        /// </summary>
        public Guid OrderId { get; set; }
    }

}