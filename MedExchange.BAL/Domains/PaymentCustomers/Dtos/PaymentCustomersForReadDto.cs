namespace MedExchange.BAL.Domains.PaymentCustomers.Dtos
{
    public record PaymentCustomersForReadDto
    {
        public Guid Id { get; set; }
        public string CustomerId { get; set; }
        public Guid EntityUsersId { get; set; }
    }
}