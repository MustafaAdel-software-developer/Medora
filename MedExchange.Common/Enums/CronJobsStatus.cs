namespace MedExchange.Common.Enums
{
    public enum CronJobsStatus
    {
        /// <summary>
        /// The job is running.
        /// </summary>
        Running = 1,

        /// <summary>
        /// The job is completed.
        /// </summary>
        Completed = 2,

        /// <summary>
        /// The job is failed.
        /// </summary>
        Failed = 3
    }
}