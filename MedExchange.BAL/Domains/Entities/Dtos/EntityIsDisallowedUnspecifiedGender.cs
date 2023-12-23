namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record EntityIsDisallowedUnspecifiedGender : BaseDto
    {
        /// <summary>
        /// Gets or sets IsDisallowedUnspecifiedGender to true or false
        /// </summary>
        public bool IsDisallowedUnspecifiedGender { get; set; }
    }
}