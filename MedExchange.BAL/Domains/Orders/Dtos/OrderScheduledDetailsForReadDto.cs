namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrderScheduledDetailsForReadDto
    {
        public List<OrderRenderedLocationsReadDto> OrderRenderedLocations { get; set; }
        public string MedicalRecordNumber { get; set; }
    }
}