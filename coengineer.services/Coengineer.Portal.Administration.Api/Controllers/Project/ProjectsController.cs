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
    /// Project controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="projectService">Project Service</param>
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        /// <summary>
        /// Get the list of projects
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects")]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjects([FromQuery] ProjectsCriteriaDto criteria)
            => Ok(await _projectService.GetProjectsAsync(criteria));

        /// <summary>
        /// Search the list of projects
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpPost]
        [Route("projects/search")]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> SearchAsync([FromBody] ProjectsCriteriaDto criteria)
            => Ok(await _projectService.GetProjectsAsync(criteria));

        /// <summary>
        /// Gets the project details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAsync(Guid id)
            => Ok(await _projectService.GetProjectAsync(id));

        /// <summary>
        /// Creates the project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
            => Ok(await _projectService.CreateProjectAsync(createEntity));

        /// <summary>
        /// Updates the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto updateEntity)
            => Ok(await _projectService.UpdateProjectAsync(id, updateEntity));

        /// <summary>
        /// Patches the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="patchEntity">Payload to patch the entity.</param>
        [HttpPatch]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectManage, PermissionCode.ProjectPatchEdit)]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] ProjectPatchDto patchEntity)
            => Ok(await _projectService.PatchProjectAsync(id, patchEntity));

        /// <summary>
        /// Deletes the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
            => Ok(await _projectService.DeleteProjectAsync(id));

        /// <summary>
        /// Clones the project by id and provided payload
        /// </summary>
        /// <param name="id">Id of the target entity to be cloned</param>
        /// <param name="payload">Information of the cloned project</param>
        [HttpPost]
        [Route("projects/{id}/clone")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
            => Ok(await _projectService.CloneProjectAsync(id, payload));

        #region Dashboard
        /// <summary>
        /// Gets the cashflow(invoices) summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/cashflow")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ProjectCashflowDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectCashflowAsync([FromQuery] ProjectCashflowCriteriaDto criteria)
            => Ok(await _projectService.GetProjectCashflowAsync(criteria));

        /// <summary>
        /// Gets the utilisation summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/utilisation")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ProjectUtilisationDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectUtilisationAsync([FromQuery] ProjectUtilisationCriteriaDto criteria)
            => Ok(await _projectService.GetProjectUtilisationAsync(criteria));

        /// <summary>
        /// Gets the revenue summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/revenue")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ProjectRevenueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectRevenueAsync([FromQuery] ProjectRevenueCriteriaDto criteria)
            => Ok(await _projectService.GetProjectRevenueAsync(criteria));

        /// <summary>
        /// Gets the projects summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/summaries")]
        [ProducesResponseType(typeof(Response<List<ProjectSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummariesAsync([FromQuery] ProjectSummaryCriteriaDto criteria)
            => Ok(await _projectService.GetProjectSummariesAsync(criteria));

        /// <summary>
        /// Gets the target project id summary
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("projects/{id}/summary")]
        [ProducesResponseType(typeof(Response<ProjectSummaryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummaryAsync(Guid id)
            => Ok(await _projectService.GetProjectSummaryAsync(id));
        #endregion

        #region Project Invoices
        /// <summary>
        /// Gets the project invoices summary
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("projects/{id}/invoices/summary")]
        [ProducesResponseType(typeof(Response<ProjectInvoiceSummaryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectInvoicesSummaryAsync(Guid id)
            => Ok(await _projectService.GetProjectInvoicesSummaryAsync(id ));

        /// <summary>
        /// Gets the project income summary based on the invoices
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="filter">Filter for the project income summary.</param>
        [HttpGet]
        [Route("projects/{id}/income-summary")]
        [ProducesResponseType(typeof(Response<List<ProjectIncomeSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectIncomeSummaryAsync(Guid id, [FromQuery] ProjectIncomeSummaryFilterDto filter)
            => Ok(await _projectService.GetProjectIncomeSummaryAsync(id, filter));
        #endregion

        #region Project Clients
        [HttpGet]
        [Route("projects/clients/{id}")]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectClientDetailAsync(Guid id)
            => Ok(await _projectService.GetProjectClientDetailAsync(id));
        #endregion
    }
}
