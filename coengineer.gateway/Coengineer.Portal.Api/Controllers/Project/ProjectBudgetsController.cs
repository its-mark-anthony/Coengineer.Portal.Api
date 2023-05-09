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
    /// Project budgets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectBudgetsController : ApiControllerBase
    {
        private readonly IApiProjectBudgetService _apiProjectBudgetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectBudgetService">API Project Budget Service</param>
        public ProjectBudgetsController(
            IMapper mapper,
            ILogger<ProjectBudgetsController> logger,

            IApiProjectBudgetService apiProjectBudgetService)
            : base(logger, mapper)
        {
            _apiProjectBudgetService = apiProjectBudgetService;
        }

        /// <summary>
        /// Get the list of project budgets
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("projects/{projectId}/budgets")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectBudgetDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetBudgetsAsync(
            Guid projectId,
            [FromQuery] ProjectBudgetCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<ProjectBudgetCriteriaDto>(criteria);
            var response = await _apiProjectBudgetService.GetProjectBudgetsAsync(projectId, apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Create project budget
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="payload">Entity payload to save.</param>
        [HttpPost]
        [Route("projects/{projectId}/budgets")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateBudgetAsync(
            Guid projectId,
            [FromBody] ProjectBudgetCreateDto payload)
        {
            var response = await _apiProjectBudgetService.CreateProjectBudgetsAsync(projectId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Update project budget
        /// </summary>
        /// <param name="id">The unique id of the budget</param>
        /// <param name="payload">Entity payload to update.</param>
        [HttpPut]
        [Route("projects/budgets/{id}")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ProjectBudgetDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateBudgetAsync(
            Guid id,
            [FromBody] ProjectBudgetUpdateDto payload)
        {
            var response = await _apiProjectBudgetService.UpdateProjectBudgetsAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project budget by id
        /// </summary>
        /// <param name="budgetId">The unique id of the budget</param>
        [HttpDelete]
        [Route("projects/budgets/{budgetId}")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteBudgetAsync(Guid budgetId)
        {
            var response = await _apiProjectBudgetService.DeleteProjectBudgetAsync(budgetId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Get the budget summary of the project
        /// </summary>
        /// <param name="projectId">The project's id.</param>
        [HttpGet]
        [Route("projects/{projectId}/budgets/summary")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectBudgetSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetBudgetSummariesAsync(Guid projectId)
        {
            var response = await _apiProjectBudgetService.GetProjectBudgetSummaryAsync(projectId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Generate and export project budget
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="payload">Export payload for filtering and exporting information</param>
        [HttpPost]
        [Route("projects/{projectId}/budgets/export")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ExportBudgetsAsync(
            Guid projectId,
            [FromBody] ReportExportRequestDto payload)
        {
            var response = await _apiProjectBudgetService.ExportAsync(projectId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Import Default Template of Budget items
        /// </summary>
        /// <param name="projectId">The unique id of the project</param>
        /// <param name="payload">Import payload for filtering</param>
        [HttpPost]
        [Route("projects/{projectId}/budgets/import-default-items")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<JobSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> ImportDefaultItemsBudgetAsync(
            Guid projectId,
            [FromBody] BudgetImportDefaultItemRequestDto payload)
        {
            var response = await _apiProjectBudgetService.ImportDefaultAsync(projectId, payload);
            return ApiResponse(response);
        }
    }
}
