namespace MedExchange.BAL.Domains.Entities.Dtos
{
    /// <summary>
    /// Data Transfer Object for editing fees and maximum service charge capacity for all practices.
    /// </summary>
    public record EditFessAndMaxChargeForAllPracticesDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the ID of the practice.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Gets or sets the fees for the practice.
        /// </summary>
        public decimal Fees { get; set; }
        /// <summary>
        /// Gets or sets the service charge capacity for the practice.
        /// </summary>
        public decimal ServiceChargeCapacity { get; set; }
        /// <summary>
        /// Gets or sets the internal fees for the practice.
        /// </summary>
        public decimal InternalPracticeFees { get; set; }
        /// <summary>
        /// Gets or sets the supply fees for the practice.
        /// </summary>
        public decimal SupplyFees { get; set; }
    }
}