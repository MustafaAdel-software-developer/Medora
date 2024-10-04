namespace MedExchange.BAL.Domains.Patients.Concretes.UnitOfWorks
{
    public class PatientsUnitOfWorks : BaseUnitOfWork<Common.Entities.Patients>, IPatientsUnitOfWork
    {
        private readonly IPatientsRepository _repository;

        public PatientsUnitOfWorks(IBaseRepository<Common.Entities.Patients> repsitory, IPatientsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

      
    }
}