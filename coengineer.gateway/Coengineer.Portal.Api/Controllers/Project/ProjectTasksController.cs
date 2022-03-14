using System;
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
    /// Project tasks controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectTasksController : ApiControllerBase
    {
        private readonly IApiProjectTaskService _apiProjectTaskService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectTaskService">API Project Task Service</param>
        public ProjectTasksController(
            IMapper mapper,
            ILogger<ProjectBudgetsController> logger,

            IApiProjectTaskService apiProjectTaskService)
            : base(logger, mapper)
        {
            _apiProjectTaskService = apiProjectTaskService;
        }

        /// <summary>
        /// Get the list of project tasks
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("{projectId}/tasks")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectTaskDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetTasksAsync(
            Guid projectId,
            [FromQuery] ProjectTasksCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ProjectTasksCriteria>(criteria);
            var response = await _apiProjectTaskService.GetProjectTasksAsync(projectId, apiCriteria);
            return ApiResponse(response);
        }
    }
}
