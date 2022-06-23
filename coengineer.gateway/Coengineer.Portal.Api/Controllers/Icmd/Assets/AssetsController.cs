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
    public class AssetsController : ApiControllerBase
    {
        private readonly IApiAssetService _apiAssetService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="mapper">Data mapper</param>
        /// <param name="logger">Data logger</param>
        /// <param name="apiAssetService">API Procurement Service</param>
        public AssetsController(
            IMapper mapper,
            ILogger<AssetsController> logger,
            IApiAssetService apiAssetService)
            : base(logger, mapper)
        {
            _apiAssetService = apiAssetService;
        }

        /// <summary>
        /// Gets the list of assets
        /// </summary>
        /// <param name="criteria">Search Criteria</param>
        [HttpGet]
        [Route("assets")]
        [ProducesResponseType(typeof(Response<List<DeviceDto>>), (int)HttpStatusCode.OK)]
        [AuthorizePermission(PermissionCode.IcmdAssetView)]
        public async Task<IActionResult> GetAssetsAsync(
            [FromQuery] AssetCriteriaDto criteria)
        {
            var response = await _apiAssetService.GetAssetsAsync(criteria);
            return ApiResponse(response);
        }

        /// <summary>
        /// Gets the Asset information by id
        /// </summary>
        /// <param name="id">Id of the entity to obtain.</param>
        [HttpGet]
        [Route("assets/{id}")]
        [ProducesResponseType(typeof(Response<DeviceDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(Response<DeviceDto>), (int)HttpStatusCode.NotFound)]
        [AuthorizePermission(PermissionCode.IcmdAssetManage)]
        public async Task<IActionResult> GetAssetAsync(Guid id)
        {
            var response = await _apiAssetService.GetAssetAsync(id);
            return ApiResponse(response);
        }
    }
}
