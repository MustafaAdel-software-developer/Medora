namespace MedExchange.BAL.Domains.PaymentCustomers.Concretes.UnitOfWorks
{
    public class PaymentCustomersUnitOfWork : BaseUnitOfWork<Common.Entities.PaymentCustomers>,
        IPaymentCustomersUnitOfWork
    {
        private readonly IPaymentCustomersRepository _repository;

        public PaymentCustomersUnitOfWork(IBaseRepository<Common.Entities.PaymentCustomers> repsitory, IPaymentCustomersRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public async Task<PaymentCustomersForReadDto> GetCustomerByEntityUserIdAsync(Guid entityUserId)
        => await _repository.GetCustomerByEntityUserIdAsync(entityUserId);
    }
}