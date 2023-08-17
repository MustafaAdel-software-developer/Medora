namespace MedExchange.Common.Entities
{
    public class CronJobs : BaseEntity
    {
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public CronJobsStatus Status { get; set; }
    }
}