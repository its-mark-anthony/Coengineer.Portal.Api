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
    /// Approval Path controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteApprovalPaths)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.BadRequest)]
    public class ApprovalPathsController : ApiControllerBase
    {
        private readonly IApiApprovalPathService _apiApprovalPathService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalPathService">API Approval Path Service</param>
        public ApprovalPathsController(
            ILogger<ProjectsController> logger,
            IApiApprovalPathService apiApprovalPathService)
            : base(logger)
        {
            _apiApprovalPathService = apiApprovalPathService;
        }

        /// <summary>
        /// Gets the list of approval paths
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest(query, page, pageSize);
            var response = await _apiApprovalPathService.GetEntitiesAsync(dbRequest);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval path details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiApprovalPathService.GetEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approval path
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ApprovalPathCreateDto payload)
        {
            var response = await _apiApprovalPathService.CreateEntityAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approval path by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApprovalPathUpdateDto payload)
        {
            var response = await _apiApprovalPathService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approval path by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiApprovalPathService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }
    }
}
