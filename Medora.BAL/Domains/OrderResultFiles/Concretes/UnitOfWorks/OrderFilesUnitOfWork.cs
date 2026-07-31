public class OrderFilesUnitOfWork : BaseUnitOfWork<OrderFiles>, IOrderFilesUnitOfWork
{
    private readonly IOrderFilesRepository _repository;

    public OrderFilesUnitOfWork(IBaseRepository<OrderFiles> repsitory, IOrderFilesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }
}