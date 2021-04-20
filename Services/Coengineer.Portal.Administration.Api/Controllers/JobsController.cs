using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost]
        [Route("search")]
        public async Task<IActionResult> SearchAsync(
            [FromBody] JobsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<JobsCriteria>(criteria, page, pageSize);
            var entities = await _jobService.GetEntitiesAsync(dbRequest);
            return Ok(entities);
        }
    }
}
