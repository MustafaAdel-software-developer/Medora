namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record TechnicalSupportCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the TechnicalSupportName of the entity.
        /// </summary>
        public string? TechnicalSupportName { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportPhoneNumber of the entity.
        /// </summary>
        public string TechnicalSupportPhoneNumber { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportEmail of the entity.
        /// </summary>
        public string TechnicalSupportEmail { get; set; }
    }
}