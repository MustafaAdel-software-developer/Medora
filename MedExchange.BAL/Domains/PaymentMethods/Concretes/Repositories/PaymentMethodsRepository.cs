namespace MedExchange.BAL.Domains.PaymentMethods.Concretes.Repositories
{
    public class PaymentMethodsRepository : BaseRepository<Common.Entities.PaymentMethods>, IPaymentMethodsRepository
    {
        public PaymentMethodsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}