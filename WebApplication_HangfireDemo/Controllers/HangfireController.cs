using Hangfire;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication_HangfireDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HangfireController : ControllerBase
    {
        [HttpPost]
        [Route("[action]")]
        public IActionResult Hello()
        {
            try
            {
                var jobId = BackgroundJob.Enqueue(() => Console.WriteLine("Hello from Hangfire!"));
                return jobId != null ? Ok(jobId) : BadRequest(); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Delay()
        {
            try
            {
                var jobId = BackgroundJob.Schedule(() => Console.WriteLine("Delay Hello from Hangfire!"), TimeSpan.FromMinutes(1));
                return jobId != null ? Ok(jobId) : BadRequest();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Update()
        {
            try
            {
                RecurringJob.AddOrUpdate("update-job", () => Console.WriteLine("periodic Hello from Hangfire!"), Cron.Minutely);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Remove()
        {
            try
            {
                RecurringJob.RemoveIfExists("update-job");
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
