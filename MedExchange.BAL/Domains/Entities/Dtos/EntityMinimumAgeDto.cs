namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record EntityMinimumAgeDto : BaseDto
    {
        /// <summary>
        /// Gets or sets HasMinimumAge to true or false
        /// </summary>
        public bool HasMinimumAge { get; set; }
        /// <summary>
        /// Gets or sets the minimum age of the entity.
        /// </summary>
        public int MinimumAge { get; set; }
    }
}