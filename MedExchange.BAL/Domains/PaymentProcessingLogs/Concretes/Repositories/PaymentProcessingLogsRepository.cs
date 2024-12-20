namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Concretes.Repositories
{
    public class PaymentProcessingLogsRepository : BaseRepository<Common.Entities.PaymentProcessingLogs>,
        IPaymentProcessingLogsRepository
    {
        public PaymentProcessingLogsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}