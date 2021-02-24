using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api
{
    [ApiController]
    [Route("jobs")]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<JobsCriteria>(query, page, pageSize);
            var entities = await _jobService.GetEntitiesAsync(dbRequest);
            return Ok(entities);
        }
    }
}
