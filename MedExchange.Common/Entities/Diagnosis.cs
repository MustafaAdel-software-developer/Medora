namespace MedExchange.Common.Entities
{
    public class Diagnosis : BaseEntity
    {
        public string Key { get; set; }
        public string? ParentId { get; set; }
        public string? Description { get; set; }
    }
}
