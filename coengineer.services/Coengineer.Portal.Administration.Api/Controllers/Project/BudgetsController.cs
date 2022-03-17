using System;
using System.Threading.Tasks;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetService budgetService;

        public BudgetsController(
            IBudgetService budgetService)
        {
            this.budgetService = budgetService;
        }

        [HttpGet]
        [Route("{projectId}/budgets")]
        public async Task<IActionResult> GetBudgetsAsync(
            Guid projectId,
            [FromQuery] ProjectBudgetCriteria criteria)
        {
            var dbRequest = new Request<ProjectBudgetCriteria>(criteria);
            criteria.ProjectId = projectId;

            var response = await budgetService.GetBudgetsAsync(dbRequest);
            return Ok(response);
        }

        [HttpPost]
        [Route("{projectId}/budgets")]
        public async Task<IActionResult> CreateBudgetAsync(
            Guid projectId,
            ProjectBudgetCreateDto payload)
        {
            var response = await budgetService.CreateBudgetAsync(projectId, payload);
            return Ok(response);
        }

        [HttpPut]
        [Route("budgets/{id}")]
        public async Task<IActionResult> UpdateBudgetAsync(
            Guid id,
            ProjectBudgetUpdateDto payload)
        {
            var response = await budgetService.UpdateBudgetAsync(id, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("budgets/{id}")]
        public async Task<IActionResult> DeleteBudgetAsync(Guid id)
        {
            var response = await budgetService.DeleteBudgetAsync(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("{projectId}/budget-summary")]
        public async Task<IActionResult> GetBudgetSummaryAsync(
            Guid projectId,
            [FromQuery] ProjectBudgetCriteria criteria)
        {
            var dbRequest = new Request<ProjectBudgetCriteria>(criteria);
            criteria.ProjectId = projectId;

            var response = await budgetService.GetBudgetSummariesAsync(dbRequest);
            return Ok(response);
        }
    }
}
