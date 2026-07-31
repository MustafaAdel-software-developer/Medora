using Medora.BAL.Domains.PaymentLinks.Dtos;

namespace Medora.BAL.Domains.ProductPrices.Concretes.Repositories
{
    public class ProductPricesRepository : BaseRepository<Common.Entities.ProductPrices>, IProductPricesRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductPricesRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}