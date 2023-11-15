using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project Resources controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectResourcesController : ApiControllerBase
    {
        private readonly IApiProjectResourceService _apiProjectResourceService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectResourceService">API Project Resource Service</param>
        public ProjectResourcesController(
            IMapper mapper,
            ILogger<ProjectBudgetsController> logger,

            IApiProjectResourceService apiProjectResourceService)
            : base(logger, mapper)
        {
            _apiProjectResourceService = apiProjectResourceService;
        }

        /// <summary>
        /// Get the list of project resources
        /// </summary>
        /// <param name="id">The unique id of the project</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{id}/resources")]
        [AuthorizePermission(
            PermissionCode.ProjectResourceView,
            PermissionCode.ProjectView
        )]
        [ProducesResponseType(typeof(Response<List<ProjectResourceSummaryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectResources(
            Guid id,
            [FromQuery] ProjectResourceCriteriaDto criteria)
        {
            var response = await _apiProjectResourceService.GetProjectResourcesAsync(id, criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Assign user and task to project resources
        /// </summary>
        /// <param name="id">The unique id of the project</param>
        /// <param name="payload">Payload to the entity to be created.</param>
        [HttpPost]
        [Route("projects/{id}/resources")]
        [AuthorizePermission(PermissionCode.ProjectResourceEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> AssignProjectResource(
            Guid id,
            [FromBody] ProjectResourceAssignDto payload)
        {
            var response = await _apiProjectResourceService.AssignProjectResourceAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Unassign user as a project resources on the task
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="id">The unique id of the project resource to be removed</param>
        [HttpDelete]
        [Route("projects/{projectId}/resources/{id}")]
        [AuthorizePermission(PermissionCode.ProjectResourceEdit)]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> RemoveProjectResource(
            Guid id,
            Guid projectId)
        {
            var response = await _apiProjectResourceService.RemoveProjectResourceAsync(id, projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the billing summary of the multiple users assigned in project
        /// </summary>
        /// <param name="id">The unique id of the project</param>
        /// <param name="criteria">Search criteria</param>
        [HttpPost]
        [Route("projects/{id}/users/billings")]
        [AuthorizePermission(
            PermissionCode.ProjectResourceView,
            PermissionCode.ProjectView
        )]
        [ProducesResponseType(typeof(Response<List<ProjectUserBillingDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchProjectUserBillingsAsync(Guid id, [FromBody] ProjectUserBillingCriteriaDto criteria)
            => ApiResponse(await _apiProjectResourceService.SearchProjectUserBillingsAsync(id, criteria));

        /// <summary>
        /// Get the billing summary of the user assigned in project
        /// </summary>
        /// <param name="id">The unique id of the project</param>
        /// <param name="userId">The unique id of the user</param>
        [HttpGet]
        [Route("projects/{id}/users/{userId}/billing")]
        [AuthorizePermission(
            PermissionCode.ProjectResourceView,
            PermissionCode.ProjectView
        )]
        [ProducesResponseType(typeof(Response<ProjectUserBillingDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectUserBillingAsync(Guid id, Guid userId)
            => ApiResponse(await _apiProjectResourceService.GetProjectUserBillingAsync(id, userId));

    }
}
