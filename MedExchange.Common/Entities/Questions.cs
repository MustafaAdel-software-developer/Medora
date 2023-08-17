namespace MedExchange.Common.Entities
{
    public class Questions : BaseEntity
    {
        public string Question { get; set; }
        public string QuestionBody { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }

    }
}
