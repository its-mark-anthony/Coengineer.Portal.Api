using System;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Coengineer.Portal.Administration.Api.Controllers
{
    [Authorize]
    [ApiController]
    public class ProjectResourceController : ControllerBase
    {
        private readonly IProjectResourceService _projectResourceService;

        public ProjectResourceController(IProjectResourceService projectResourceService)
        {
            _projectResourceService = projectResourceService;
        }

        [HttpGet]
        [Route("projects/{id}/resources")]
        public async Task<IActionResult> GetProjectResources(
            Guid id,
            [FromQuery] ProjectResourceCriteriaDto criteria)
        {
            var projects = await _projectResourceService.GetProjectResourcesAsync(id, criteria);
            return Ok(projects);
        }

        [HttpPost]
        [Route("projects/{id}/resources")]
        public async Task<IActionResult> AssignProjectResource(
            Guid id,
            [FromBody] ProjectResourceAssignDto payload)
        {
            var projects = await _projectResourceService.AssignProjectResourceAsync(id, payload);
            return Ok(projects);
        }

        [HttpDelete]
        [Route("projects/{projectId}/resources/{id}")]
        public async Task<IActionResult> RemoveProjectResource(
            Guid id,
            Guid projectId)
        {
            var projects = await _projectResourceService.RemoveProjectResourceAsync(id, projectId);
            return Ok(projects);
        }

        [HttpPost]
        [Route("projects/{id}/users/billings")]
        public async Task<IActionResult> SearchProjectUserBillingsAsync(Guid id, [FromBody] ProjectUserBillingCriteriaDto criteria)
            => Ok(await _projectResourceService.SearchProjectUserBillingsAsync(id, criteria));

        [HttpGet]
        [Route("projects/{id}/users/{userId}/billing")]
        public async Task<IActionResult> GetProjectUserBillingAsync(Guid id, Guid userId)
            => Ok(await _projectResourceService.GetProjectUserBillingAsync(id, userId));
    }
}
