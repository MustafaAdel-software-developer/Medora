namespace MedExchange.BAL.Domains.Patients.Concretes.Repositories
{
    public class PatientsRepository : BaseRepository<Common.Entities.Patients>, IPatientsRepository
    {
        public PatientsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}