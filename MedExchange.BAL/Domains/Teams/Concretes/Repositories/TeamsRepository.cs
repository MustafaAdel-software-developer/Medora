namespace MedExchange.BAL.Domains.Team.Concretes.Repositories
{
    public class TeamsRepository : BaseRepository<Teams>, ITeamsRepository
    {
        private readonly ISieveProcessor _sieveProcessor;
        private readonly ApplicationDbContext _dbContext;
        private readonly ICurrentUser _currentUser;

        public TeamsRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, ICurrentUser currentUser) : base(dbContext)
        {
            _sieveProcessor = sieveProcessor;
            _dbContext = dbContext;
            _currentUser = currentUser;
        }
    }
}
