using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api
{
    [ApiController]
    [Route(ApiConstants.ApiRouteJobs)]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        [Route("connection")]
        public async Task<IActionResult> GetConnectionAsync()
        {
            var entities = await _jobService.GetConnectionAsync();
            return Ok(entities);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] JobsCriteria criteria)
        {
            var dbRequest = new Request<JobsCriteria>(criteria);
            var entities = await _jobService.GetJobsAsync(dbRequest);
            return Ok(entities);
        }
    }
}
