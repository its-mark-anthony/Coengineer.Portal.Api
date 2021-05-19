using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Coengineer.Portal.ApiClient;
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
    [Route(ApiConstants.ApiRouteApprovals)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalsController : ApiControllerBase
    {
        private readonly IApiApprovalService _apiApprovalService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalService">API Approvals Service</param>
        public ApprovalsController(
            ILogger<ApprovalsController> logger,
            IApiApprovalService apiApprovalService)
            : base(logger)
        {
            _apiApprovalService = apiApprovalService;
        }

        /// <summary>
        /// Searches the approval status of the given request
        /// </summary>
        /// <param name="request">Approval status request body</param>
        [HttpPost]
        [Route("entity-status")]
        [AuthorizePermission(
            PermissionCode.TimeOffView,
            PermissionCode.TimesheetView
        )]
        [ProducesResponseType(typeof(Response<List<ApprovalStatusDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchEntityApprovalStatusAsync(
            [FromBody] ApprovalStatusRequestDto request)
        {
            var response = await _apiApprovalService.SearchApprovalStatusAsync(request);
            return ApiResponse(response);
        }
    }
}
