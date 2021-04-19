using System;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Project controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteProjects)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class ProjectsController : ApiControllerBase
    {
        private readonly IApiProjectService _apiProjectService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiProjectService">API Project Service</param>
        public ProjectsController(
            ILogger<ProjectsController> logger,
            IApiProjectService apiProjectService)
            : base(logger)
        {
            _apiProjectService = apiProjectService;
        }

        /// <summary>
        /// Search the list of projects
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ProjectDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ProjectsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiProjectService.SearchEntitiesAsync(criteria, paging, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.ProjectView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProjectService.GetEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto payload)
        {
            var response = await _apiProjectService.CreateEntityAsync(payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto payload)
        {
            var response = await _apiProjectService.UpdateEntityAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiProjectService.DeleteEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones the project by id and provided payload
        /// </summary>
        /// <param name="id">Id of the target entity to be cloned</param>
        /// <param name="payload">Information of the cloned project</param>
        [HttpPost]
        [Route("{id}/clone")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CloneAsync(Guid id, [FromBody] ProjectCloneDto payload)
        {
            var response = await _apiProjectService.CloneProjectAsync(id, payload, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the list of project tasks
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/tasks/search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> SearchProjectTasksAsync(
            [FromBody] TasksCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiProjectService.SearchProjectTasksAsync(id, criteria, paging);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project task details by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="taskId">Project Task Id</param>
        [HttpGet]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetProjectTaskAsync(Guid id, Guid taskId)
        {
            var response = await _apiProjectService.GetProjectTaskAsync(id, taskId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project task
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="createPayload">Entity payload to create.</param>
        [HttpPost]
        [Route("{id}/tasks")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateProjectTaskAsync(
            Guid id,
            [FromBody] ProjectTaskCreateDto createPayload)
        {
            var response = await _apiProjectService.CreateProjectTaskAsync(id, createPayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the project by id
        /// </summary>
        /// <param name="id">Project Id</param>
        /// <param name="taskId">Task Id to be updated.</param>
        /// <param name="updatePayload">Payload to update the Project Task.</param>
        [HttpPut]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateProjectTaskAsync(
            Guid id,
            Guid taskId,
            [FromBody] ProjectTaskUpdateDto updatePayload)
        {
            var response = await _apiProjectService.UpdateProjectTaskAsync(id, taskId, updatePayload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project task by id
        /// </summary>
        /// <param name="id">Project Task</param>
        /// <param name="taskId">Task Id to be Deleted</param>
        [HttpDelete]
        [Route("{id}/tasks/{taskId}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectTaskDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteProjectTaskAsync(Guid id, Guid taskId)
        {
            var response = await _apiProjectService.DeleteProjectTaskAsync(id, taskId);
            return ApiResponse(response);
        }
    }
}
