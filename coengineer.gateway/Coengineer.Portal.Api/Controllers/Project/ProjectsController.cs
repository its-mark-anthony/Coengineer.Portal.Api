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
using Coengineer.Portal.Core.Authentication;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectsController : ApiControllerBase
    {
        private readonly IApiProjectService _apiProjectService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectService">API Project Service</param>
        public ProjectsController(
            IMapper mapper,
            ILogger<ProjectsController> logger,
            IApiProjectService apiProjectService)
            : base(logger, mapper)
        {
            _apiProjectService = apiProjectService;
        }

        /// <summary>
        /// Get the list of projects
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects")]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAllAsync([FromQuery] ProjectsCriteriaDto criteria)
        {
            var response = await _apiProjectService.GetProjectsAsync(criteria, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("projects/{id}")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProjectService.GetProjectAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("projects")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto payload)
        {
            var response = await _apiProjectService.CreateProjectAsync(payload);
            return ApiResponse(response);
        }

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
        public async Task<IActionResult> UpdateAsync(
            Guid id,
            [FromBody] ProjectUpdateDto payload)
        {
            var response = await _apiProjectService.UpdateProjectAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Patches the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPatch]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectManage, PermissionCode.ProjectPatchEdit)]
        public async Task<IActionResult> PatchAsync(
            Guid id,
            [FromBody] ProjectPatchDto payload)
        {
            var response = await _apiProjectService.PatchProjectAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("projects/{id}")]
        [ProducesResponseType(typeof(Response<bool>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiProjectService.DeleteProjectAsync(id);
            return ApiResponse(response);
        }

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
        {
            var response = await _apiProjectService.CloneProjectAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        #region Dashboard
        /// <summary>
        /// Gets the cashflow(invoices) summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/cashflow")]
        [ProducesResponseType(typeof(Response<ProjectCashflowDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectCashflowAsync([FromQuery] ProjectCashflowCriteriaDto criteria)
            => ApiResponse(await _apiProjectService.GetProjectCashflowAsync(criteria));

        /// <summary>
        /// Gets the utilisation summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/utilisation")]
        [ProducesResponseType(typeof(Response<List<ProjectUtilisationDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectUtilisationAsync([FromQuery] ProjectUtilisationCriteriaDto criteria)
            => ApiResponse(await _apiProjectService.GetProjectUtilisationAsync(criteria));

        /// <summary>
        /// Gets the revenue summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/revenue")]
        [ProducesResponseType(typeof(Response<List<ProjectRevenueDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectRevenueAsync([FromQuery] ProjectRevenueCriteriaDto criteria)
            => ApiResponse(await _apiProjectService.GetProjectRevenueAsync(criteria));

        /// <summary>
        /// Gets the projects summary
        /// </summary>
        /// <param name="criteria">The filter for the projects.</param>
        [HttpGet]
        [Route("projects/summaries")]
        [ProducesResponseType(typeof(Response<List<ProjectSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummariesAsync([FromQuery] ProjectSummaryCriteriaDto criteria)
            => ApiResponse(await _apiProjectService.GetProjectSummariesAsync(criteria));

        /// <summary>
        /// Gets the target project id summary
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("projects/{id}/summary")]
        [ProducesResponseType(typeof(Response<List<ProjectSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummaryAsync(Guid id)
            => ApiResponse(await _apiProjectService.GetProjectSummaryAsync(id));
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
            => ApiResponse(await _apiProjectService.GetProjectInvoicesSummaryAsync(id));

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
            => ApiResponse(await _apiProjectService.GetProjectIncomeSummaryAsync(id, filter));
        #endregion

        #region Project Clients
        [HttpGet]
        [Route("projects/clients/{id}")]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ClientDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectClientDetailAsync(Guid id)
            => ApiResponse(await _apiProjectService.GetProjectClientDetailAsync(id));
        #endregion
    }
}