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
        /// Gets the list of positions
        /// </summary>
        /// <param name="query">Query string to filter. Defaults to all if not provided.</param>
        /// <param name="page">Page to display. Defaults to first page if not provided.</param>
        /// <param name="pageSize">Number of records to display per page. Default to max(1000) if not provided.</param>
        [HttpGet]
        [AuthorizePermission(PermissionCode.PositionView)]
        [ProducesResponseType(typeof(ServiceCollectionResponse<PositionDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAsync(
            string query,
            int page = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            var dbRequest = new DbRequest<PositionsCriteria>(query, page, pageSize);
            var response = await _apiPositionService.GetEntitiesAsync(dbRequest, ApiRequester.Admin);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the position details by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("{id}")]
        [AuthorizePermission(PermissionCode.PositionView)]
        [ProducesResponseType(typeof(ServiceEntityResponse<PositionDto>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var response = await _apiPositionService.GetEntityAsync(id, ApiRequester.Admin);
            return ApiResponse(response);
        }
    }
}
