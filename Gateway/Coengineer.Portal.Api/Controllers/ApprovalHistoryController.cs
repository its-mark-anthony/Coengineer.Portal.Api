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
    [Route(ApiConstants.ApiRouteApprovalHistories)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    public class ApprovalHistoryController : ApiControllerBase
    {
        private readonly IApiApprovalHistoryService _apiApprovalHistoryService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiApprovalHistoryService">API Approval History Service</param>
        public ApprovalHistoryController(
            ILogger<ApprovalHistoryController> logger,
            IApiApprovalHistoryService apiApprovalHistoryService)
            : base(logger)
        {
            _apiApprovalHistoryService = apiApprovalHistoryService;
        }

        /// <summary>
        /// Searches the list of approvers
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.TimeOffEdit)]
        [AuthorizePermission(PermissionCode.TimesheetEdit)]
        [ProducesResponseType(typeof(Response<List<ApprovalHistoryDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] ApprovalHistoriesCriteria criteria)
        {
            var response = await _apiApprovalHistoryService.SearchEntitiesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
