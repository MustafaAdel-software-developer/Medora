namespace MedExchange.BAL.Domains.Location.Dtos
{
    public record ItemInServicesDto
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public bool IsTemplate { get; set; }
        public string Description { get; set; }
    }
}
