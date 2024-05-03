namespace MedExchange.BAL.Domains.Team.Concretes.UnitOfWorks
{
    public class TeamsUnitOfWork : BaseUnitOfWork<Teams>, ITeamsUnitOfWork
    {
        private readonly ITeamsRepository _repository;

        public TeamsUnitOfWork(IBaseRepository<Teams> repsitory, ITeamsRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
    }
}
