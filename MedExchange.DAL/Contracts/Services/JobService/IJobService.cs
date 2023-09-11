namespace MedExchange.DAL.Contracts.Services.JobService;

public interface IJobService
{
    public Task<Response[]> RunAllTasks(string actionKey = null, string actionForce = null);
}