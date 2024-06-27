namespace MedExchange.BAL.Domains.Location.Dtos
{
    public record LocationForReadDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the location name.
        /// </summary>
        public string Name { get; set; }
        public Guid Id { get; set; }
        public AddressesForReadDto Address { get; set; }
        public bool IsEnabled { get; set; }
        public List<ServiceCapabilitiesForReadDto> Capabilities { get; set; } = new();
    }
}