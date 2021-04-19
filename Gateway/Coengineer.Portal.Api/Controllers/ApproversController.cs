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
    /// Approvers controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRouteApprovers)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.BadRequest)]
    public class ApproversController : ApiControllerBase
    {
        private readonly IApiApproverService _apiApproverService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApproverService">API Approver Service</param>
        public ApproversController(
            ILogger<ProjectsController> logger,
            IApiApproverService apiApproverService)
            : base(logger)
        {
            _apiApproverService = apiApproverService;
        }

        /// <summary>
        /// Search the list of approvers
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<ApproverDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApproversCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiApproverService.SearchEntitiesAsync(criteria, paging);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approver details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiApproverService.GetEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approver
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ApproverCreateDto payload)
        {
            var response = await _apiApproverService.CreateEntityAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApproverUpdateDto payload)
        {
            var response = await _apiApproverService.UpdateEntityAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ServiceEntityResponse<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiApproverService.DeleteEntityAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the available users for approver
        /// </summary>
        [HttpGet]
        [Route("available-users")]
        [ProducesResponseType(typeof(ServiceCollectionResponse<UserDto>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> GetAvailableUsersAsync()
        {
            var response = await _apiApproverService.GetAvailableUsersAsync();
            return ApiResponse(response);
        }
    }
}
