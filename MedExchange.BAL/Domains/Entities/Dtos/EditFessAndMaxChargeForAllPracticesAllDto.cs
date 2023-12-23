namespace MedExchange.BAL.Domains.Entities.Dtos
{
    /// <summary>
    /// Data Transfer Object for editing fees and maximum service charge capacity for multiple practices.
    /// </summary>
    public record EditFessAndMaxChargeForAllPracticesAllDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the list of practice DTOs for admin updates.
        /// </summary>
        public List<EditFessAndMaxChargeForAllPracticesDto> practicesForAdminUpdateDtos { get; set; }
    }
}
