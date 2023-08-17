namespace MedExchange.Common.Entities
{
    public class Notes : BaseEntity
    {
        public string NoteBody { get; set; }
        public string SendBy { get; set; }
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
    }
}