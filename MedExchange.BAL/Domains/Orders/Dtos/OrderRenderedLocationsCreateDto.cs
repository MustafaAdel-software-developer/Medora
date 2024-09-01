namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public class OrderRenderedLocationsCreateDto
    {
        public Guid LocationId { get; set; }
        public bool IsPreferredByPatient { get; set; }
    }
}
