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
    /// Position controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [Route(ApiConstants.ApiRoutePositions)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class PositionsController : ApiControllerBase
    {
        private readonly IApiPositionService _apiPositionService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiPositionService">API Position Service</param>
        public PositionsController(
            IMapper mapper,
            ILogger<PositionsController> logger,
            IApiPositionService apiPositionService)
                : base(logger, mapper)
        {
            _apiPositionService = apiPositionService;
        }

        /// <summary>
        /// Search the list of positions
        /// </summary>
        /// <param name="criteria">Search criteria for filtering</param>
        [HttpPost]
        [Route("search")]
        [AuthorizePermission(PermissionCode.PositionView)]
        [ProducesResponseType(typeof(Response<List<PositionDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> SearchAsync(
            [FromBody] PositionsCriteriaDto criteria)
        {
            var response = await _apiPositionService.SearchPositionsAsync(criteria, ApiRequester.Admin);
            return ApiResponse(response);
        }
    }
}
