namespace MedExchange.BAL.Domains.PaymentCustomers.Contracts.UnitOfWorks
{
    public interface IPaymentCustomersUnitOfWork : IBaseUnitOfWork<Common.Entities.PaymentCustomers>
    {
        public Task<PaymentCustomersForReadDto> GetCustomerByEntityUserIdAsync(Guid entityUserId);
    }
}