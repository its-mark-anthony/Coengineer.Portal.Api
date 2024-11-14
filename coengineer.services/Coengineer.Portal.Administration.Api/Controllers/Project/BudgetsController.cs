using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    /// <summary>
    /// Project budgets controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetService budgetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="budgetService">Project Budget Service</param>
        public BudgetsController(IBudgetService budgetService)
        {
            this.budgetService = budgetService;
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
        public async Task<IActionResult> GetBudgetsAsync(Guid projectId, [FromQuery] ProjectBudgetCriteriaDto criteria)
        {
            criteria.ProjectId = projectId;
            criteria.IncludeComputation ??= true;   // Default to true
            var response = await budgetService.GetBudgetsAsync(criteria);
            return Ok(response);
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
        public async Task<IActionResult> CreateBudgetAsync(Guid projectId, ProjectBudgetCreateDto payload)
        {
            var response = await budgetService.CreateBudgetAsync(projectId, payload);
            return Ok(response);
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
        public async Task<IActionResult> UpdateBudgetAsync(Guid id, [FromBody] ProjectBudgetUpdateDto payload)
        {
            var response = await budgetService.UpdateBudgetAsync(id, payload);
            return Ok(response);
        }

        /// <summary>
        /// Deletes the project budget by id
        /// </summary>
        /// <param name="id">The unique id of the budget</param>
        [HttpDelete]
        [Route("projects/budgets/{id}")]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteBudgetAsync(Guid id)
        {
            var response = await budgetService.DeleteBudgetAsync(id);
            return Ok(response);
        }

        /// <summary>
        /// Get the budget summary of the project
        /// </summary>
        /// <param name="projectId">The project's id.</param>
        [HttpGet]
        [Route("projects/{projectId}/budgets/summary")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectBudgetSummaryDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetBudgetSummaryAsync(Guid projectId)
        {
            var response = await budgetService.GetBudgetSummaryAsync(projectId);
            return Ok(response);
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
            var response = await budgetService.ImportDefaultAsync(projectId, payload);
            return Ok(response);
        }
    }
}