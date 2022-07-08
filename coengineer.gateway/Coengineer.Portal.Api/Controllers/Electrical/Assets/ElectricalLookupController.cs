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
    /// Electrical (Asset) Controller class
    /// </summary>
    [Authorize]
    [ApiController]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Unauthorized)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.Forbidden)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response<>), (int)HttpStatusCode.InternalServerError)]
    public class ElectricalLookupController : ApiControllerBase
    {
        private readonly IApiElectricalLookupService _electricalLookupService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="electricalLookupService">API Electrical Lookup Service</param>
        public ElectricalLookupController(
            IMapper mapper,
            ILogger<ElectricalLookupController> logger,
            IApiElectricalLookupService electricalLookupService)
            : base(logger, mapper)
        {
            _electricalLookupService = electricalLookupService;
        }

        /// <summary>
        /// Gets the list of Asset options
        /// </summary>
        [HttpGet]
        [Route("electrical/lookup/assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.ElectricalAssetView)]
        public async Task<IActionResult> GetAssetsAsync()
        {
            var response = await _electricalLookupService.GetAssetsAsync();
            return ApiResponse(response);
        }
    }
}
