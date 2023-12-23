namespace MedExchange.BAL.Domains.Entities.Dtos
{
    /// <summary>
    /// Data transfer object for updating all practices for admin in bulk.
    /// </summary>
    public record AllPracticesForAdminUpdateAllDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the list of practices for admin update.
        /// </summary>
        public List<AllPracticesForAdminUpdateDto> practicesForAdminUpdateDtos { get; set; }
    }

}
