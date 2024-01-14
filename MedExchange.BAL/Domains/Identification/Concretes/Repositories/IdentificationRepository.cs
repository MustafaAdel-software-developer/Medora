namespace MedExchange.BAL.Domains.Identification.Concretes.Repositories
{
    public class IdentificationRepository : BaseRepository<Identifications>, IIdentificationRepository
    {
        public IdentificationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}