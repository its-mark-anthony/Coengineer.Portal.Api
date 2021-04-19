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
        /// Searches the list of approval paths
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ApprovalPathDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApprovalPathsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiApprovalPathService.SearchEntitiesAsync(criteria, paging);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approval path details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.NotFound)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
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
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiApprovalPathService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Search the items on the specified approval path id
        /// </summary>
        /// <param name="id">Id of the user where to obtain the approval-paths</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("{id}/items/search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ApprovalPathItemDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ApprovalPathItemDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> SearchApprovalPathItemsAsync(
            [FromBody] ApprovalPathItemsCriteria criteria,
            Guid id,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiApprovalPathService.SearchApprovalPathItemsAsync(id, criteria, paging);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approval path item to the specified approval path id
        /// </summary>
        /// <param name="id">Id of the approval path</param>
        /// <param name="payload">Create approval path item payload</param>
        [HttpPost]
        [Route("{id}/items")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathItemDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CreateApprovalPathItemAsync(
            Guid id,
            [FromBody] ApprovalPathItemCreateDto payload)
        {
            var response = await _apiApprovalPathService.CreateApprovalPathItemAsync(
                id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approval path item to the specified approval path id
        /// </summary>
        /// <param name="id">Id of the approval path</param>
        /// <param name="itemId">Id of the approval path item</param>
        /// <param name="payload">Update approval path item payload</param>
        [HttpPut]
        [Route("{id}/items/{itemId}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathItemDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> UpdateApprovalPathItemAsync(
            Guid id,
            Guid itemId,
            [FromBody] ApprovalPathItemUpdateDto payload)
        {
            var response = await _apiApprovalPathService.UpdateApprovalPathItemAsync(
                id, itemId, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approval path item specified on the approval path
        /// </summary>
        /// <param name="id">Id of the approval path where the approval path item is attached</param>
        /// <param name="approvalPathItemId">Id of the approval path item to be deleted</param>
        [HttpDelete]
        [Route("{id}/items/{approvalPathItemId}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathItemDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> DeleteUserModuleApprovalPathAsync(
            Guid id,
            Guid approvalPathItemId)
        {
            var response = await _apiApprovalPathService.DeleteApprovalPathItemAsync(id, approvalPathItemId);
            return ApiResponse(response);
        }

        /// <summary>
        /// Clones a new approval path based from the input details and existing approval path
        /// </summary>
        /// <param name="id">Approval path id to clone</param>
        /// <param name="payload">Approval path details</param>
        [HttpPost]
        [Route("{id}/clone")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApprovalPathDetailsDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApprovalPathEdit)]
        public async Task<IActionResult> CloneAsync(
            Guid id,
            [FromBody] ApprovalPathCloneDto payload)
        {
            var response = await _apiApprovalPathService.CloneAsync(id, payload);
            return ApiResponse(response);
        }
    }
}
