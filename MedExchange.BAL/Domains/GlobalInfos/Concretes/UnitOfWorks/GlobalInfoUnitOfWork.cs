namespace MedExchange.BAL.Domains.GlobalInfos.Concretes.UnitOfWorks
{
    public class GlobalInfoUnitOfWork : BaseUnitOfWork<GlobalInfo>, IGlobalInfoUnitOfWork
    {
        private readonly IGlobalInfoRepository _repository;

        public GlobalInfoUnitOfWork(IBaseRepository<GlobalInfo> repsitory, IGlobalInfoRepository repository) : base(repsitory)
        {
            _repository = repository;
        }

        public Task<GlobalInfo> GetGlobalInfoDetails()
                    => _repository.GetGlobalInfoDetails();
    }
}