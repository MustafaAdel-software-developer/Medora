namespace MedExchange.Common.Entities
{
    public class EntityNotes : BaseEntity
    {
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public NoteType NoteType { get; set; }
        public string Note { get; set; }
    }
}
