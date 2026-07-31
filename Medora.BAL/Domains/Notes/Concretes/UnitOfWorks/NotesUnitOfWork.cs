public class NotesUnitOfWork : BaseUnitOfWork<Notes>, INotesUnitOfWork
{
    private readonly INotesRepository _repository;

    public NotesUnitOfWork(IBaseRepository<Notes> repsitory, INotesRepository repository) : base(repsitory)
    {
        _repository = repository;
    }
}