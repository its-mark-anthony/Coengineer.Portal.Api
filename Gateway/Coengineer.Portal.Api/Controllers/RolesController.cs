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
    /// Roles controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteRoles)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.BadRequest)]
    public class RolesController : ApiControllerBase
    {
        private readonly IApiRoleService _apiRoleService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiRoleService">API Role Service</param>
        public RolesController(
            ILogger<ProjectsController> logger,
            IApiRoleService apiRoleService)
            : base(logger)
        {
            _apiRoleService = apiRoleService;
        }

        /// <summary>
        /// Search the list of roles
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<RoleDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.RoleView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] RolesCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiRoleService.SearchEntitiesAsync(criteria, paging);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the role details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.RoleView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiRoleService.GetEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the role
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.RoleEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] RoleCreateDto payload)
        {
            var response = await _apiRoleService.CreateEntityAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the role by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.RoleEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] RoleUpdateDto payload)
        {
            var response = await _apiRoleService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the role by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RoleDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.RoleEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiRoleService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the role permissions
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/permissions/search")]
        [ProducesResponseType(typeof(ServiceEntityResponse<RolePermissionDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<RolePermissionDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.RoleView)]
        public async Task<IActionResult> SearchRolePermissionsAsync(
            [FromBody] RolePermissionsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiRoleService.SearchRolePermissionsAsync(id, criteria, paging);
            return ApiResponse(response);
        }
    }
}
