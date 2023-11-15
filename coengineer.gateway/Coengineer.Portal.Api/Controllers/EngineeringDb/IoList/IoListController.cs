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
    public class IoListController : ApiControllerBase
    {
        private readonly IApiIoListService _apiIoListService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiIoListService">API IO List Service</param>
        public IoListController(
            IMapper mapper,
            ILogger<IoListController> logger,
            IApiIoListService apiIoListService)
            : base(logger, mapper)
        {
            _apiIoListService = apiIoListService;
        }

        /// <summary>
        /// Gets the list of io
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("io-list")]
        [ProducesResponseType(typeof(Response<List<IoListDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.EngineeringDbIoListView)]
        public async Task<IActionResult> GetIoListAsync(
            [FromQuery] IoListCriteriaDto criteria)
        {
            var response = await _apiIoListService.GetIoListAsync(criteria);
            return ApiResponse(response);
        }
    }
}
