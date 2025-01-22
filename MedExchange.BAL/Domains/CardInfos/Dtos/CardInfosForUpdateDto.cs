namespace MedExchange.BAL.Domains.CardInfos.Dtos
{
    /// <summary>
    /// Represents a data transfer object (DTO) for updating card information.
    /// </summary>
    public record CardInfosForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets a value indicating whether the card is set as default.
        /// </summary>
        public bool IsDefault { get; set; }
    }

}