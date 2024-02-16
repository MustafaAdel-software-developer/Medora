namespace MedExchange.BAL.Domains.DueDiligence.Dtos
{
    public record DueDiligenceForReadDto : BaseDto
    {
        public Guid PracticeId { get; set; }
        public string PracticeName { get; set; }
        public decimal Fee { get; set; }
        public bool ShowFeeToaster { get; set; }
    }
}