using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api
{
    /// <summary>
    /// Jobs controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="jobService">Job Service</param>
        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        /// <summary>
        /// Gets the job connection
        /// </summary>
        [HttpGet]
        [Route("jobs/connection")]
        [ProducesResponseType(typeof(Response<JobConnectionDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> GetConnectionAsync()
        {
            var entities = await _jobService.GetConnectionAsync();
            return Ok(entities);
        }

        /// <summary>
        /// Get the list of jobs
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("jobs")]
        [ProducesResponseType(typeof(Response<List<JobDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> GetAllAsync([FromQuery] JobsCriteriaDto criteria)
        {
            var entities = await _jobService.GetJobsAsync(criteria);
            return Ok(entities);
        }
    }
}
