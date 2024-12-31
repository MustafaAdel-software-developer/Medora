namespace MedExchange.BAL.Domains.PaymentCustomers.Contracts.Repositories
{
    public interface IPaymentCustomersRepository : IBaseRepository<Common.Entities.PaymentCustomers>
    {
        public Task<PaymentCustomersForReadDto> GetCustomerByEntityUserIdAsync(Guid entityUserId);
    }
}