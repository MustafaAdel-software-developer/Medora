namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    /// <summary>
    /// Data transfer object for creating a payment link.
    /// </summary>
    public record PaymentLinkForCreateDto
    {
        /// <summary>
        /// Gets or sets the quantity of the product.
        /// </summary>
        public long Quantity { get; set; }

        /// <summary>
        /// Gets or sets the URL to redirect to on successful payment.
        /// </summary>
        public string SuccessUrl { get; set; }

        /// <summary>
        /// Gets or sets the ID of the order associated with the payment link.
        /// </summary>
        public Guid OrderId { get; set; }

        /// <summary>
        /// Gets or sets the product details for which the payment link is created.
        /// </summary>
        public CreateProductWithPrice ProductWithPrice { get; set; }
    }

}