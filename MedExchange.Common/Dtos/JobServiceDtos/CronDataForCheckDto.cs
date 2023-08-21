namespace MedExchange.Common.Dtos.JobServiceDtos
{
    public record CronDataForCheckDto
    {
        public bool IsRunnable { get; set; }
        public DbContext DbContext { get; set; }
        public Guid CronId { get; set; }
    }
}