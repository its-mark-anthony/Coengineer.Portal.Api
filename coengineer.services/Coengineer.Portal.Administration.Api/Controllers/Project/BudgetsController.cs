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
            [FromQuery] ProjectBudgetCriteriaDto criteria)
        {
            criteria.ProjectId = projectId;
            var response = await budgetService.GetBudgetsAsync(criteria);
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
        [Route("{projectId}/budgets/summary")]
        public async Task<IActionResult> GetBudgetSummaryAsync(Guid projectId)
        {
            var response = await budgetService.GetBudgetSummaryAsync(projectId);
            return Ok(response);
        }

        [HttpPost]
        [Route("{projectId}/budgets/import-default-items")]
        public async Task<IActionResult> ImportDefaultItemsBudgetAsync(
            Guid projectId,
            [FromBody] BudgetImportDefaultItemRequestDto payload)
        {
            var response = await budgetService.ImportDefaultAsync(projectId, payload);
            return Ok(response);
        }
    }
}
