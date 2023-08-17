namespace MedExchange.Common.Entities
{
    public class CptCodes : BaseEntity
    {
        public CptCodes()
        {
            BillableItems = new HashSet<BillableItems>();
        }
        public string CPTCode { get; set; }
        public string? CriticalMod { get; set; }
        public string FriendlyFull { get; set; }
        public string FriendlyShort { get; set; }
        public string Description { get; set; }
        public ICollection<BillableItems> BillableItems { get; set; }
    }
}