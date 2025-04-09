namespace MedExchange.BAL.Domains.SmsLinks.Concretes.UnitOfWorks
{
    public class SmsLinksUnitOfWork : BaseUnitOfWork<Common.Entities.SmsLinks>, ISmsLinksUnitOfWork
    {
        private readonly ISmsLinksRepository _repository;

        public SmsLinksUnitOfWork(IBaseRepository<Common.Entities.SmsLinks> repsitory,
            ISmsLinksRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}