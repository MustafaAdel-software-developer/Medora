public class NotesRepository : BaseRepository<Notes>, INotesRepository
{
    public NotesRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}