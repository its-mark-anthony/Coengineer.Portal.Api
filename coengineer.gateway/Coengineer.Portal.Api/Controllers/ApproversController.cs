using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Approvers controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApproversController : ApiControllerBase
    {
        private readonly IApiApproverService _apiApproverService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApproverService">API Approver Service</param>
        public ApproversController(
            IMapper mapper,
            ILogger<ApproversController> logger,
            IApiApproverService apiApproverService)
            : base(logger, mapper)
        {
            _apiApproverService = apiApproverService;
        }

        /// <summary>
        /// Gets the list of approvers
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("approvers")]
        [ProducesResponseType(typeof(Response<List<ApproverDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] ApproversCriteriaDto criteria)
        {
            var response = await _apiApproverService.GetAllApproversAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the approver details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiApproverService.GetApproverAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Creates the approver
        /// </summary>
        /// <param name="payload">Entity payload to create.</param>
        [HttpPost]
        [Route("approvers")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> CreateAsync([FromBody] ApproverCreateDto payload)
        {
            var response = await _apiApproverService.CreateApproverAsync(payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Updates the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be updated.</param>
        /// <param name="payload">Payload to update the entity.</param>
        [HttpPut]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.UnprocessableEntity)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ApproverUpdateDto payload)
        {
            var response = await _apiApproverService.UpdateApproverAsync(id, payload);
            return ApiResponse(response);
        }

        /// <summary>
        /// Deletes the approver by id
        /// </summary>
        /// <param name="id">Id of the target entity to be deleted.</param>
        [HttpDelete]
        [Route("approvers/{id}")]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<ApproverDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.ApproverEdit)]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var response = await _apiApproverService.DeleteApproverAsync(id);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the available users for approver
        /// </summary>
        [HttpGet]
        [Route("approvers/available-users")]
        [ProducesResponseType(typeof(Response<List<UserDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ApproverView)]
        public async Task<IActionResult> GetAvailableUsersAsync()
        {
            var response = await _apiApproverService.GetAvailableUsersAsync();
            return ApiResponse(response);
        }
    }
}
