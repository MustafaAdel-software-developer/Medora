using MedExchange.BAL.Domains.PaymentLinks.Contracts.Repositories;

namespace MedExchange.BAL.Domains.PaymentLinks.Concretes.Repositories
{
    public class PaymentLinksRepository : BaseRepository<Common.Entities.PaymentLinks>, IPaymentLinksRepository
    {
        public PaymentLinksRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}