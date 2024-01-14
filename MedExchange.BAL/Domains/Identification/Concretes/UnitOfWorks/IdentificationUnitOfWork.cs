namespace MedExchange.BAL.Domains.Identification.Concretes.UnitOfWorks
{
    public class IdentificationUnitOfWork : BaseUnitOfWork<Identifications>, IIdentificationUnitOfWork
    {
        private readonly IIdentificationRepository _repository;

        public IdentificationUnitOfWork(IBaseRepository<Identifications> repsitory, IIdentificationRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}