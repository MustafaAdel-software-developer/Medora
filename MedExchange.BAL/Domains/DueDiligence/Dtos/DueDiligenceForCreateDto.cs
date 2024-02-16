namespace MedExchange.BAL.Domains.DueDiligence.Dtos
{
    public record DueDiligenceForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the Identification Id of the created identification.
        /// </summary>
        public Guid IdentificationId { get; set; }
    }
}