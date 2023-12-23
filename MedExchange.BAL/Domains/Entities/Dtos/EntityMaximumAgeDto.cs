namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record EntityMaximumAgeDto : BaseDto
    {
        /// <summary>
        /// Gets or sets HasMaximumAge to true or false
        /// </summary>
        public bool HasMaximumAge { get; set; }
        /// <summary>
        /// Gets or sets the maximum age of the entity.
        /// </summary>
        public int MaximumAge { get; set; }
    }
}