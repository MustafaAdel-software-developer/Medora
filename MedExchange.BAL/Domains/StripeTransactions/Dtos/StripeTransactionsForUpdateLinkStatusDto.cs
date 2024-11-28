namespace MedExchange.BAL.Domains.StripeTransactions.Dtos
{
    /// <summary>
    /// Data transfer object for updating the status of a Stripe transaction link.
    /// </summary>
    public record StripeTransactionsForUpdateLinkStatusDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the ID of the order associated with the Stripe transaction link.
        /// </summary>
        public Guid OrderId { get; set; }
        [JsonIgnore]
        public bool IsExpired { get; set; }
        public bool? RefundPartial { get; set; } = false; // for non-refundable supply items
    }
}