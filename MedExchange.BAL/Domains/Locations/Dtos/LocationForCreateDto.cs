namespace MedExchange.BAL.Domains.Location.Dtos
{
    public record LocationForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the location name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the data for creating an entity location address.
        /// </summary>
        public AddressesForCreateDto Address { get; set; }
    }
}