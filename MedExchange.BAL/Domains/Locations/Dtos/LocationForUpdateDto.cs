namespace MedExchange.BAL.Domains.Location.Dtos
{
    public record LocationForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the location name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the data for updating an entity location address.
        /// </summary>
        public AddressesForUpdateDto Address { get; set; }
    }
}