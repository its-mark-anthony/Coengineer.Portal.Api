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
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(
            IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpPost]
        [Route("projects/search")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<List<ProjectDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync([FromBody] ProjectsCriteriaDto criteria)
            => Ok(await _projectService.GetProjectsAsync(criteria));

        [HttpGet]
        [Route("projects/{id}")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(Response<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAsync(Guid id)
            => Ok(await _projectService.GetProjectAsync(id));

        [HttpPost]
        [Route("projects")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto createEntity)
            => Ok(await _projectService.CreateProjectAsync(createEntity));

        [HttpPut]
        [Route("projects/{id}")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto updateEntity)
            => Ok(await _projectService.UpdateProjectAsync(id, updateEntity));

        [HttpPatch]
        [Route("projects/{id}")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> PatchAsync(Guid id, [FromBody] ProjectPatchDto patchEntity)
            => Ok(await _projectService.PatchProjectAsync(id, patchEntity));

        [HttpDelete]
        [Route("projects/{id}")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteAsync(Guid id)
            => Ok(await _projectService.DeleteProjectAsync(id));

        [HttpPost]
        [Route("projects/{id}/clone")]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(Response<IdResponseDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
            => Ok(await _projectService.CloneProjectAsync(id, payload));

        [HttpGet]
        [Route("projects/cashflow")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<ProjectCashflowDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectCashflowAsync([FromQuery] ProjectCashflowCriteriaDto criteria)
            => Ok(await _projectService.GetProjectCashflowAsync(criteria));

        [HttpGet]
        [Route("projects/utilisation")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ProjectUtilisationDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectUtilisationAsync([FromQuery] ProjectUtilisationCriteriaDto criteria)
            => Ok(await _projectService.GetProjectUtilisationAsync(criteria));

        [HttpGet]
        [Route("projects/revenue")]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        [ProducesResponseType(typeof(Response<List<ProjectRevenueDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetProjectRevenueAsync([FromQuery] ProjectRevenueCriteriaDto criteria)
            => Ok(await _projectService.GetProjectRevenueAsync(criteria));

        [HttpGet]
        [Route("projects/summaries")]
        [ProducesResponseType(typeof(Response<List<ProjectSummaryDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummariesAsync([FromQuery] ProjectSummaryCriteriaDto criteria)
            => Ok(await _projectService.GetProjectSummariesAsync(criteria));

        [HttpGet]
        [Route("projects/{id}/summary")]
        [ProducesResponseType(typeof(Response<ProjectSummaryDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectManage)]
        public async Task<IActionResult> GetProjectSummaryAsync(Guid id)
            => Ok(await _projectService.GetProjectSummaryAsync(id));
    }
}
