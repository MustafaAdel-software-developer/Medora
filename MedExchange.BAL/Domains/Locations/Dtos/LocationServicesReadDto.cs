namespace MedExchange.BAL.Domain.Locations.Dtos
{
    public record LocationServicesReadDto
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public string Description { get; set; }
        public bool IsEnabled { get; set; }
    }
}
