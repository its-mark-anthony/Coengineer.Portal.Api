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
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.BadRequest)]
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
        /// Gets the list of projects
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ProjectDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _apiProjectService.GetEntitiesAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the project details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiProjectService.GetEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the project
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ProjectCreateDto payload)
        {
            var response = await _apiProjectService.CreateEntityAsync(payload);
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProjectUpdateDto payload)
        {
            var response = await _apiProjectService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the project by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ProjectDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ProjectEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiProjectService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }
    }
}
