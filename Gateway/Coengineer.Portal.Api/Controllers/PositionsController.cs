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
    /// Position controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRoutePositions)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(ServiceResponseBase), (int)HttpStatusCode.InternalServerError)]
    public class PositionsController : ApiControllerBase
    {
        private readonly IApiPositionService _apiPositionService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger">Data logger</param>
        /// <param name="apiPositionService">API Position Service</param>
        public PositionsController(
            ILogger<PositionsController> logger,
            IApiPositionService apiPositionService)
                : base(logger)
        {
            _apiPositionService = apiPositionService;
        }

        /// <summary>
        /// Search the list of positions
        /// </summary>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.PositionView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<PositionDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] PositionsCriteria criteria,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var paging = new Paging(page, pageSize);
            var response = await _apiPositionService.SearchEntitiesAsync(criteria, paging, ApiRequester.Admin);
            return ApiResponse(response);
        }
    }
}
