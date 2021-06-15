using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Jobs controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteJobs)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class JobsController : ApiControllerBase
    {
        private readonly IApiJobService _apiJobService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiJobService">API Job Service</param>
        public JobsController(
            IMapper mapper,
            ILogger<ProjectsController> logger,
            IApiJobService apiJobService)
            : base(logger, mapper)
        {
            _apiJobService = apiJobService;
        }

        /// <summary>
        /// Gets the job connection
        /// </summary>
        [HttpGet]
        [Route("connection")]
        [ProducesResponseType(typeof(Response<JobConnectionDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> GetConnectionAsync()
        {
            var response = await _apiJobService.GetConnectionAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the list of jobs
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(Response<List<JobDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] JobsCriteriaDto criteria)
        {
            var response = await _apiJobService.SearchJobsAsync(criteria);
            return ApiResponse(response);
        }
    }
}
