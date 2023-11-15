using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Project Resources controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectResourceController : ControllerBase
    {
        private readonly IProjectResourceService _projectResourceService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="projectResourceService">Project Resource Service</param>
        public ProjectResourceController(IProjectResourceService projectResourceService)
        {
            _projectResourceService = projectResourceService;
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
        public async Task<IActionResult> GetProjectResources(Guid id, [FromQuery] ProjectResourceCriteriaDto criteria)
        {
            var projects = await _projectResourceService.GetProjectResourcesAsync(id, criteria);
            return Ok(projects);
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
        public async Task<IActionResult> AssignProjectResource(Guid id, [FromBody] ProjectResourceAssignDto payload)
        {
            var projects = await _projectResourceService.AssignProjectResourceAsync(id, payload);
            return Ok(projects);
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
        public async Task<IActionResult> RemoveProjectResource(Guid id, Guid projectId)
        {
            var projects = await _projectResourceService.RemoveProjectResourceAsync(id, projectId);
            return Ok(projects);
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
            => Ok(await _projectResourceService.SearchProjectUserBillingsAsync(id, criteria));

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
            => Ok(await _projectResourceService.GetProjectUserBillingAsync(id, userId));
    }
}
