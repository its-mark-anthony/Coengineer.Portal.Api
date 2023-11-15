using AutoMapper;
using Coengineer.Portal.ApiClient;
using Coengineer.Portal.Core.Authentication;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Coengineer.Portal.Api.Controllers
{
    /// <summary>
    /// Engineering DB (Asset) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class CablesController : ApiControllerBase
    {
        private readonly IApiCableService _apiCableService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiCableService">API Cables Service</param>
        public CablesController(
            IMapper mapper,
            ILogger<CablesController> logger,
            IApiCableService apiCableService)
            : base(logger, mapper)
        {
            _apiCableService = apiCableService;
        }

        /// <summary>
        /// Gets the list of cables
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("cables")]
        [ProducesResponseType(typeof(Response<List<CableDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbCableView)]
        public async Task<IActionResult> GetCablesAsync(
            [FromQuery] CableCriteriaDto criteria)
        {
            var response = await _apiCableService.GetCablesAsync(criteria);
            return ApiResponse(response);
        }
    }
}
