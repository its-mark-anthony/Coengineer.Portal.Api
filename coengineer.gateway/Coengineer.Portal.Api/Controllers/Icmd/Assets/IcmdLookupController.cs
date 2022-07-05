using System;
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
    /// Icmd (Asset) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class IcmdLookupController : ApiControllerBase
    {
        private readonly IApiIcmdLookupService _icmdLookupService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="icmdLookupService">API Icmd Lookup Service</param>
        public IcmdLookupController(
            IMapper mapper,
            ILogger<IcmdLookupController> logger,
            IApiIcmdLookupService icmdLookupService)
            : base(logger, mapper)
        {
            _icmdLookupService = icmdLookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("electrical/lookup/assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.IcmdAssetView)]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _icmdLookupService.GetAssetsAsync();
            return ApiResponse(response);
        }
    }
}
