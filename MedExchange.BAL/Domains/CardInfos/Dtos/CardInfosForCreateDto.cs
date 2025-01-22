namespace MedExchange.BAL.Domains.CardInfos.Dtos
{
    /// <summary>
    /// Represents a data transfer object (DTO) for creating a card information.
    /// </summary>
    public record CardInfosForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the card number.
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// Gets or sets the CVV (Card Verification Value) code.
        /// </summary>
        public string CVV { get; set; }

        /// <summary>
        /// Gets or sets the cardholder's name.
        /// </summary>
        public string CardHolderName { get; set; }

        /// <summary>
        /// Gets or sets the expiry month of the card.
        /// </summary>
        public int ExpiryMonth { get; set; }

        /// <summary>
        /// Gets or sets the expiry year of the card.
        /// </summary>
        public int ExpiryYear { get; set; }
    }

}