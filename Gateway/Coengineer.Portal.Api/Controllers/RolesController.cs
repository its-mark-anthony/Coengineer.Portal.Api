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
    /// Roles controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteRoles)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class RolesController : ApiControllerBase
    {
        private readonly IApiRoleService _apiRoleService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiRoleService">API Role Service</param>
        public RolesController(
            IMapper mapper,
            ILogger<ProjectsController> logger,
            IApiRoleService apiRoleService)
            : base(logger, mapper)
        {
            _apiRoleService = apiRoleService;
        }

        /// <summary>
        /// Search the list of roles
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(Response<List<RoleDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.RoleView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] RolesCriteriaDto criteria)
        {
            var apiCriteria = mapper.Map<RolesCriteria>(criteria);
            var response = await _apiRoleService.SearchEntitiesAsync(apiCriteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the role details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.NotFound)]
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
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<RoleDto>), (int)HttpStatusCode.NotFound)]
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
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/permissions/search")]
        [ProducesResponseType(typeof(Response<RolePermissionDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<RolePermissionDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.RoleView)]
        public async Task<IActionResult> SearchRolePermissionsAsync(
            [FromBody] RolePermissionsCriteriaDto criteria,
            Guid id)
        {
            var response = await _apiRoleService.SearchRolePermissionsAsync(id, criteria);
            return ApiResponse(response);
        }
    }
}
