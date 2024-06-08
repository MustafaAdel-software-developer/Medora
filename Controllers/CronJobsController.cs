namespace MedExchange.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [CronAuthorization]
    public class CronJobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public CronJobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="actionForce"></param>
        /// <param name="actionKey"></param>
        /// <returns>
        /// Returns an HTTP 200 OK response if cron task/tasks run successfully .
        /// Returns an HTTP 400 bad request if the cron task/tasks failed to run.
        /// </returns>
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet("RunAllTasks")]
        public async Task<IActionResult> RunAllTasks([FromQuery] string actionForce, [FromQuery] string actionKey)
        {
            var result = await _jobService.RunAllTasks(actionKey, actionForce);

            var responseArray = result;

            if (responseArray.All(r => r.Status is ResponseMessages.Success or ResponseMessages.Warning))
            {
                return Ok(responseArray);
            }
            return BadRequest(responseArray);
        }
    }
}