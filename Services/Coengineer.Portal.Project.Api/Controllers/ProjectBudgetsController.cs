using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Project.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    public class ProjectBudgetsController : ControllerBase
    {
        private readonly IBudgetService budgetService;

        public ProjectBudgetsController(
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
        [Route("{projectId}/budgets/{budgetId}")]
        public async Task<IActionResult> UpdateBudgetAsync(
            Guid projectId,
            Guid budgetId,
            ProjectBudgetUpdateDto payload)
        {
            var response = await budgetService.UpdateBudgetAsync(projectId, budgetId, payload);
            return Ok(response);
        }

        [HttpDelete]
        [Route("budgets/{id}")]
        public async Task<IActionResult> DeleteBudgetAsync(Guid id)
        {
            var response = await budgetService.DeleteBudgetAsync(id);
            return Ok(response);
        }
    }
}
