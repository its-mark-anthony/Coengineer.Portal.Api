using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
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
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.BadRequest)]
    public class JobsController : ApiControllerBase
    {
        private readonly IApiJobService _apiJobService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiJobService">API Job Service</param>
        public JobsController(
            ILogger<ProjectsController> logger,
            IApiJobService apiJobService)
            : base(logger)
        {
            _apiJobService = apiJobService;
        }

        /// <summary>
        /// Gets the job connection
        /// </summary>
        [HttpGet]
        [Route("connection")]
        [ProducesResponseType(typeof(ServiceEntityResponse<JobConnectionDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> GetConnectionAsync()
        {
            var response = await _apiJobService.GetConnectionAsync();
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the list of jobs
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<JobDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.JobView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] JobsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiJobService.SearchEntitiesAsync(criteria, paging);
            return ApiResponse(response);
        }
    }
}
