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
    /// Engineering DB (Asset) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class EngineeringDbLookupController : ApiControllerBase
    {
        private readonly IApiEngineeringDbLookupService _engineeringDbLookupService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="engineeringDbLookupService">API Engineering DB Lookup Service</param>
        public EngineeringDbLookupController(
            IMapper mapper,
            ILogger<EngineeringDbLookupController> logger,
            IApiEngineeringDbLookupService engineeringDbLookupService)
            : base(logger, mapper)
        {
            _engineeringDbLookupService = engineeringDbLookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("engineeringdb/lookup/assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbAssetView)]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _engineeringDbLookupService.GetAssetsAsync();
            return ApiResponse(response);
        }
    }
}
