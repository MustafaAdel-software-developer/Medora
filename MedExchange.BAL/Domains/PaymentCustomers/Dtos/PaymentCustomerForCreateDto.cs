namespace MedExchange.BAL.Domains.PaymentCustomers.Dtos
{
    public record PaymentCustomerForCreateDto
    {
        public Guid Id { get; init; }
        public Guid EntityUsersId { get; init; }
        public Guid CustomerId { get; init; }
        public string PaymentMethodId { get; init; }
    }
}