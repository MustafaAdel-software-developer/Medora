namespace MedExchange.BAL.Domains.ProductPrices.Concretes.UnitOfWorks
{
    public class ProductPricesUnitOfWork : BaseUnitOfWork<Common.Entities.ProductPrices>, IProductPricesUnitOfWork
    {
        private readonly IProductPricesRepository _repository;

        public ProductPricesUnitOfWork(IProductPricesRepository repository) : base(repository)
        {
            _repository = repository;
        }
    }
}